using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TsaStyleGuide.Models.Config;
using Azure;
using Azure.AI.Projects;
using System.Text;
using static TsaStyleGuide.Models.TypesAndConstants;
using System.Collections.Concurrent;

namespace TsaStyleGuide.Services
{
    public class TsaAgentService
    {
        private readonly IOptions<AgentConfig> _agentConfig;
        private readonly ILogger<TsaAgentService> _logger;
        private readonly Agent _agent;
        private readonly AgentsClient _client;
        
        // Cache instruction strings to avoid allocations
        private static readonly string ADD_HTML_INSTRUCTIONS = $"\n\n||****return the response as properly formed compliant HTML Always include the doctype declaration at the beginning of the HTML document." +
                        $"Use the <html> element with the appropriate lang attribute. Specify the character encoding within the <head> section. Ensure the <title> element contains relevant content." +
                        $"Ensure all HTML elements are properly nested and closed. Use consistent indentation to enhance readability. Ensure the HTML is accessible by using semantic elements and attributes." +
                        $"****||\n\n";
        private static readonly string ADD_TEXT_INSTRUCTIONS = $"\n\n||****return the response as text****||\n\n";
        private static readonly string ADD_RTF_INSTRUCTIONS = $"\n\n||****return the response in rtf format****||\n\n";

        // Thread concurrency cache for high-performance scenarios
        private static readonly ConcurrentDictionary<string, DateTime> _recentThreads = new();

        public TsaAgentService(
            IOptions<AgentConfig> agentConfig,
            ILoggerFactory loggerFactory,
            Agent agent,
            AgentsClient client)
        {
            _ = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
            _ = agent ?? throw new ArgumentNullException(nameof(agent));
            _ = client ?? throw new ArgumentNullException(nameof(client));

            _agentConfig = agentConfig ?? throw new ArgumentNullException(nameof(agentConfig));
            _logger = loggerFactory.CreateLogger<TsaAgentService>();
            _agent = agent;
            _client = client;
        }

        public async Task<string> RunAgentConversation(string userMessage, TextReturnType textReturnType)
        {
            // Pre-allocate a large enough buffer for most responses
            var messageBuilder = new StringBuilder(capacity: 4096);

            _logger.LogInformation("Using pre-initialized agent with ID: {AgentId}", _agent.Id);

            // Create a thread with proper exception handling
            AgentThread? thread = null;
            try
            {
                var createThreadResponse = await _client.CreateThreadAsync().ConfigureAwait(false);
                thread = createThreadResponse.Value;
                _logger.LogInformation("Created new thread with ID: {ThreadId}", thread.Id);
                
                // Record thread usage for future cleanup
                _recentThreads[thread.Id] = DateTime.UtcNow;
                CleanupOldThreads();

                // Apply format-specific instructions without string concatenation overhead
                string messageWithInstructions = ApplyFormatInstructions(userMessage, textReturnType);

                // Create message
                Response<ThreadMessage> messageResponse = await _client.CreateMessageAsync(
                    thread.Id,
                    MessageRole.User,
                    messageWithInstructions).ConfigureAwait(false);
                
                ThreadMessage message = messageResponse.Value;
                _logger.LogDebug("Added user message to thread {ThreadId}", thread.Id);

                // Start run
                Response<ThreadRun> runResponse = await _client.CreateRunAsync(
                    thread.Id,
                    _agent.Id).ConfigureAwait(false);

                ThreadRun run = runResponse.Value;
                _logger.LogInformation("Started agent run {RunId} on thread {ThreadId}", run.Id, thread.Id);

                // Poll with exponential backoff to reduce unnecessary API calls
                var pollingDelay = TimeSpan.FromMilliseconds(250);
                const int maxPollingDelay = 1000; // Max 1 second between polls
                const double backoffFactor = 1.5;

                do
                {
                    await Task.Delay(pollingDelay).ConfigureAwait(false);
                    runResponse = await _client.GetRunAsync(thread.Id, runResponse.Value.Id).ConfigureAwait(false);
                    _logger.LogDebug("Run status: {RunStatus}", runResponse.Value.Status);
                    
                    // Increase polling delay with a cap
                    pollingDelay = TimeSpan.FromMilliseconds(
                        Math.Min(pollingDelay.TotalMilliseconds * backoffFactor, maxPollingDelay));
                }
                while (runResponse.Value.Status == RunStatus.Queued
                    || runResponse.Value.Status == RunStatus.InProgress);

                _logger.LogInformation("Run completed with status: {RunStatus}", runResponse.Value.Status);

                // Get messages efficiently
                Response<PageableList<ThreadMessage>> messagesResponse = await _client.GetMessagesAsync(thread.Id).ConfigureAwait(false);
                IReadOnlyList<ThreadMessage> messages = messagesResponse.Value.Data;

                // Process messages and append to builder
                foreach (ThreadMessage threadMessage in messages)
                {
                    if (threadMessage.Role == MessageRole.Agent)
                    {
                        foreach (MessageContent contentItem in threadMessage.ContentItems)
                        {
                            if (contentItem is MessageTextContent textItem)
                            {
                                messageBuilder.Append(textItem.Text);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in agent conversation");
                return $"Error: {ex.Message}";
            }
            finally
            {
                // Clean up the thread asynchronously to not block the response
                if (thread != null)
                {
                    _ = Task.Run(async () => 
                    {
                        try
                        {
                            _logger.LogInformation("Cleaning up thread {ThreadId}", thread.Id);
                            await _client.DeleteThreadAsync(thread.Id).ConfigureAwait(false);
                            _recentThreads.TryRemove(thread.Id, out _);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Failed to delete thread {ThreadId}", thread.Id);
                        }
                    });
                }
            }

            // Clean instructions from the final response
            return CleanInstructions(messageBuilder.ToString());
        }

        private static string ApplyFormatInstructions(string message, TextReturnType textReturnType)
        {
            return textReturnType switch
            {
                TextReturnType.RTF => message + ADD_RTF_INSTRUCTIONS,
                TextReturnType.TEXT => message + ADD_TEXT_INSTRUCTIONS,
                TextReturnType.HTML => message + ADD_HTML_INSTRUCTIONS,
                _ => message
            };
        }

        private static string CleanInstructions(string content)
        {
            if (string.IsNullOrEmpty(content)) return content;
            
            return content
                .Replace(ADD_HTML_INSTRUCTIONS, string.Empty)
                .Replace(ADD_TEXT_INSTRUCTIONS, string.Empty)
                .Replace(ADD_RTF_INSTRUCTIONS, string.Empty);
        }

        private void CleanupOldThreads()
        {
            // Only keep threads from last 30 minutes
            var expiryTime = DateTime.UtcNow.AddMinutes(-30);
            var oldThreads = _recentThreads.Where(kvp => kvp.Value < expiryTime).ToList();
            
            foreach (var thread in oldThreads)
            {
                _recentThreads.TryRemove(thread.Key, out _);
                _logger.LogDebug("Removed expired thread {ThreadId} from tracking", thread.Key);
            }
        }
    }
}
