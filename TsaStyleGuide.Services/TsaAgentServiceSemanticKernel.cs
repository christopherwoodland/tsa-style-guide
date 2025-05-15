using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using static TsaStyleGuide.Models.TypesAndConstants;
using System.Text;
using TsaStyleGuide.Services;
using Microsoft.SemanticKernel;
using System.Runtime.CompilerServices;
using System.Collections.Concurrent;

public class TsaAgentServiceSemanticKernel
{
    private readonly ILogger<TsaAgentService> _logger;
    private readonly ChatCompletionAgent _agent;
    
    // Cache instruction strings to avoid allocations
    private static readonly string ADD_HTML_INSTRUCTIONS = $"\n\n||****return the response as properly formed compliant HTML Always include the doctype declaration at the beginning of the HTML document." +
                    $"Use the <html> element with the appropriate lang attribute. Specify the character encoding within the <head> section. Ensure the <title> element contains relevant content." +
                    $"Ensure all HTML elements are properly nested and closed. Use consistent indentation to enhance readability. Ensure the HTML is accessible by using semantic elements and attributes." +
                    $"****||\n\n";
    private static readonly string ADD_TEXT_INSTRUCTIONS = $"\n\n||****return the response as text****||\n\n";
    private static readonly string ADD_RTF_INSTRUCTIONS = $"\n\n||****return the response in rtf format****||\n\n";
    
    // Thread pool for processing messages
    private static readonly ConcurrentDictionary<string, ChatHistoryAgentThread> _threadPool = new();

    public TsaAgentServiceSemanticKernel(
        ILoggerFactory loggerFactory,
        ChatCompletionAgent agent)
    {
        _ = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _ = agent ?? throw new ArgumentNullException(nameof(agent));

        _logger = loggerFactory.CreateLogger<TsaAgentService>();
        _agent = agent;
    }

    /// <summary>
    /// Streams agent conversation responses with optimized performance
    /// </summary>
    /// <param name="userMessage">The message from the user</param>
    /// <param name="textReturnType">The desired return format</param>
    /// <returns>An async enumerable of text chunks</returns>
    public async IAsyncEnumerable<string> StreamAgentConversation(
        string userMessage,
        TextReturnType textReturnType,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Get thread ID based on hash of message contents to enable reuse of similar queries
        string threadId = ComputeThreadId(userMessage);
        
        // Get or create thread from pool to avoid repeated allocations
        var agentThread = _threadPool.GetOrAdd(threadId, _ => new ChatHistoryAgentThread());

        // Append format instructions without creating new strings
        string messageWithInstructions = AppendFormatInstructions(userMessage, textReturnType);

        // Reuse message object
        var message = new ChatMessageContent(AuthorRole.User, messageWithInstructions);

        // Process responses using a helper method to avoid yield in try/catch
        await foreach (var response in ProcessAgentResponsesAsync(message, agentThread, cancellationToken))
        {
            yield return response;
        }
    }

    // Helper method to handle exception logic separately from yield statements
    private async IAsyncEnumerable<string> ProcessAgentResponsesAsync(
        ChatMessageContent message,
        ChatHistoryAgentThread agentThread,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Get the response stream outside any try/catch
        IAsyncEnumerable<AgentResponseItem<ChatMessageContent>> responseStream;

        try
        {
            // Just get the stream, don't enumerate it yet
            responseStream =_agent.InvokeAsync(message, agentThread);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogError(ex, "Error initializing agent response stream");

            // Handle thread pool cleanup
            if (_threadPool.Count > 100)
            {
                CleanThreadPool();
            }

            // Create a single-item stream with error message - no cast needed
            responseStream = CreateErrorStream($"Error: {ex.Message}");
        }

        // Now enumerate the stream outside any try/catch
        await foreach (var response in responseStream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            // For normal responses
            if (response?.Message.Content is { Length: > 0 } content)
            {
                // Process and yield the content
                string cleanedResponse = NeedsInstructionCleaning(content)
                    ? CleanInstructions(content)
                    : content;

                yield return cleanedResponse;
            }
        }
    }
    /// <summary>
    /// Creates an async stream containing a single error message for error handling.
    /// </summary>
    /// <param name="errorMessage">The error message to include in the stream.</param>
    /// <returns>An async enumerable with a single AgentResponseItem containing the error message.</returns>
    private static async IAsyncEnumerable<AgentResponseItem<ChatMessageContent>> CreateErrorStream(
        string errorMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Create a ChatHistoryAgentThread to match what's used in the main code flow
        var chatHistoryThread = new ChatHistoryAgentThread();

        // Create the error message with the Assistant role
        var errorContent = new ChatMessageContent(AuthorRole.Assistant, errorMessage);

        // Create and yield the AgentResponseItem wrapping both the message and thread
        yield return new AgentResponseItem<ChatMessageContent>(
            errorContent,          // The message content
            chatHistoryThread      // Use the same thread type as the main code
        );
    }


    public async Task<string> RunAgentConversation(string userMessage, TextReturnType textReturnType)
    {
        var messageBuilder = new StringBuilder(capacity: 8096); // Pre-allocate reasonable buffer
        ChatHistoryAgentThread agentThread = new();

        string messageWithInstructions = AppendFormatInstructions(userMessage, textReturnType);
        var message = new ChatMessageContent(AuthorRole.User, messageWithInstructions);
        
        try
        {
            await foreach (ChatMessageContent response in _agent.InvokeAsync(message, agentThread).ConfigureAwait(false))
            {
                // Append response without checking for null content repeatedly
                if (response?.Content is { Length: > 0 } content)
                {
                    messageBuilder.Append(content);
                }
            }

            return CleanInstructions(messageBuilder.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RunAgentConversation");
            return $"Error: {ex.Message}";
        }
    }

    // Helper methods for better performance

    private static string ComputeThreadId(string message)
    {
        // Simple hash function to generate thread ID
        return (message.Length.ToString() + message.GetHashCode().ToString()).Substring(0, Math.Min(10, message.Length));
    }

    private static string AppendFormatInstructions(string message, TextReturnType textReturnType)
    {
        return textReturnType switch
        {
            TextReturnType.RTF => message + ADD_RTF_INSTRUCTIONS,
            TextReturnType.TEXT => message + ADD_TEXT_INSTRUCTIONS,
            TextReturnType.HTML => message + ADD_HTML_INSTRUCTIONS,
            _ => message
        };
    }

    private static bool NeedsInstructionCleaning(string content)
    {
        return content.Contains("||****");
    }

    private static string CleanInstructions(string content)
    {
        return content
            .Replace(ADD_HTML_INSTRUCTIONS, string.Empty)
            .Replace(ADD_TEXT_INSTRUCTIONS, string.Empty)
            .Replace(ADD_RTF_INSTRUCTIONS, string.Empty);
    }

    private void CleanThreadPool()
    {
        // Remove oldest threads to keep pool size manageable
        var keysToRemove = _threadPool.Keys.Take(_threadPool.Count - 50).ToList();
        foreach (var key in keysToRemove)
        {
            _threadPool.TryRemove(key, out _);
        }
        _logger.LogInformation("Cleaned thread pool, removed {Count} old threads", keysToRemove.Count);
    }
}
