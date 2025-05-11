using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TsaStyleGuide.Models.Config;
using Azure;
using Azure.AI.Projects;
using System.Text;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.Services
{
    public class TsaAgentService
    {
        private readonly IOptions<AgentConfig> _agentConfig;
        private readonly ILogger<TsaAgentService> _logger;
        private readonly Agent _agent;
        private readonly AgentsClient _client;
        private const string ADD_HTML_INSTRUCTIONS = $"\n\n||****return the response as properly formed compliant HTML Always include the doctype declaration at the beginning of the HTML document." +
                        $"Use the <html> element with the appropriate lang attribute. Specify the character encoding within the <head> section. Ensure the <title> element contains relevant content." +
                        $"Ensure all HTML elements are properly nested and closed. Use consistent indentation to enhance readability. Ensure the HTML is accessible by using semantic elements and attributes." +
                        $"****||\n\n";
        private const string ADD_TEXT_INSTRUCTIONS = $"\n\n||****return the response as text****||\n\n";
        private const string ADD_RTF_INSTRUCTIONS = $"\n\n||****return the response in rtf format****||\n\n";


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
            var messageBuilder = new StringBuilder();

            _logger.LogInformation("Using pre-initialized agent with ID: {AgentId}", _agent.Id);

            // Create a new thread dynamically instead of using hardcoded thread ID
            Response<AgentThread> createThreadResponse = await _client.CreateThreadAsync();
            AgentThread thread = createThreadResponse.Value;
            _logger.LogInformation("Created new thread with ID: {ThreadId}", thread.Id);
            //userMessage = $"Clear up the following text: {userMessage}";

            switch (textReturnType)
            {
                case TextReturnType.RTF:
                    userMessage += ADD_RTF_INSTRUCTIONS;
                    break;
                case TextReturnType.TEXT:
                    userMessage += ADD_TEXT_INSTRUCTIONS;
                    break;

                case TextReturnType.HTML:
                    userMessage += ADD_HTML_INSTRUCTIONS;
                    break;
                default: break;
            }

            try
            {
                Response<ThreadMessage> messageResponse = await _client.CreateMessageAsync(
                    thread.Id,
                    MessageRole.User,
                    userMessage);
                ThreadMessage message = messageResponse.Value;
                _logger.LogDebug("Added user message to thread {ThreadId}", thread.Id);

                Response<ThreadRun> runResponse = await _client.CreateRunAsync(
                    thread.Id,
                    _agent.Id);

                ThreadRun run = runResponse.Value;
                _logger.LogInformation("Started agent run {RunId} on thread {ThreadId}", run.Id, thread.Id);

                // Poll until the run reaches a terminal status
                do
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(500));
                    runResponse = await _client.GetRunAsync(thread.Id, runResponse.Value.Id);
                    _logger.LogDebug("Run status: {RunStatus}", runResponse.Value.Status);
                }
                while (runResponse.Value.Status == RunStatus.Queued
                    || runResponse.Value.Status == RunStatus.InProgress);

                _logger.LogInformation("Run completed with status: {RunStatus}", runResponse.Value.Status);

                Response<PageableList<ThreadMessage>> messagesResponse = await _client.GetMessagesAsync(thread.Id);
                IReadOnlyList<ThreadMessage> messages = messagesResponse.Value.Data;

                // Process messages
                foreach (ThreadMessage threadMessage in messages)
                {
                    _logger.LogDebug("{Timestamp} - {Role}: Message received",
                        threadMessage.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"), threadMessage.Role);

                    foreach (MessageContent contentItem in threadMessage.ContentItems)
                    {
                        if (contentItem is MessageTextContent textItem)
                        {
                            // Instead of Console.Write, just add to return value
                            messageBuilder.Append(textItem.Text);
                        }
                    }
                }
            }
            finally
            {
                // Clean up by deleting the thread when done
                try
                {
                    _logger.LogInformation("Cleaning up thread {ThreadId}", thread.Id);
                    await _client.DeleteThreadAsync(thread.Id);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to delete thread {ThreadId}", thread.Id);
                }
            }
            return messageBuilder.ToString().Replace(ADD_HTML_INSTRUCTIONS, "").Replace(ADD_TEXT_INSTRUCTIONS, "").Replace(ADD_RTF_INSTRUCTIONS, "");
        }
    }
}
