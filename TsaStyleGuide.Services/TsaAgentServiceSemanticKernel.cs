using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using static TsaStyleGuide.Models.TypesAndConstants;
using System.Text;
using TsaStyleGuide.Services;
using Microsoft.SemanticKernel;
using System.Runtime.CompilerServices;

public class TsaAgentServiceSemanticKernel
{
    private readonly ILogger<TsaAgentService> _logger;
    private readonly ChatCompletionAgent _agent;
    private const string ADD_HTML_INSTRUCTIONS = $"\n\n||****return the response as properly formed compliant HTML Always include the doctype declaration at the beginning of the HTML document." +
                    $"Use the <html> element with the appropriate lang attribute. Specify the character encoding within the <head> section. Ensure the <title> element contains relevant content." +
                    $"Ensure all HTML elements are properly nested and closed. Use consistent indentation to enhance readability. Ensure the HTML is accessible by using semantic elements and attributes." +
                    $"****||\n\n";
    private const string ADD_TEXT_INSTRUCTIONS = $"\n\n||****return the response as text****||\n\n";
    private const string ADD_RTF_INSTRUCTIONS = $"\n\n||****return the response in rtf format****||\n\n";

    public TsaAgentServiceSemanticKernel(
        ILoggerFactory loggerFactory,
        ChatCompletionAgent agent)
    {
        _ = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _ = agent ?? throw new ArgumentNullException(nameof(agent));

        _logger = loggerFactory.CreateLogger<TsaAgentService>();
        _agent = agent;
    }

    // In TsaAgentServiceSemanticKernel.cs
    /// <summary>
    /// Streams agent conversation responses with optimized performance
    /// </summary>
    /// <param name="userMessage">The message from the user</param>
    /// <param name="textReturnType">The desired return format</param>
    /// <returns>An async enumerable of text chunks</returns>
    //public async IAsyncEnumerable<string> StreamAgentConversation2(string userMessage, TextReturnType textReturnType)
    //{
    //    // Create a new chat thread for this conversation
    //    ChatHistoryAgentThread agentThread = new();

    //    // Add format-specific instructions
    //    switch (textReturnType)
    //    {
    //        case TextReturnType.RTF:
    //            userMessage += ADD_RTF_INSTRUCTIONS;
    //            break;
    //        case TextReturnType.TEXT:
    //            userMessage += ADD_TEXT_INSTRUCTIONS;
    //            break;
    //        case TextReturnType.HTML:
    //            userMessage += ADD_HTML_INSTRUCTIONS;
    //            break;
    //    }

    //    // Create message and invoke agent
    //    var message = new ChatMessageContent(AuthorRole.User, userMessage);

    //    try
    //    {
    //        // Stream each response chunk as it arrives
    //        await foreach (var response in _agent.InvokeAsync(message, agentThread).ConfigureAwait(false))
    //        {
    //            if (response != null && !string.IsNullOrEmpty(response.Message.Content))
    //            {
    //                // Clean the response of any instruction markers
    //                string cleanedResponse = response.Message.Content
    //                    .Replace(ADD_HTML_INSTRUCTIONS, "")
    //                    .Replace(ADD_TEXT_INSTRUCTIONS, "")
    //                    .Replace(ADD_RTF_INSTRUCTIONS, "");

    //                yield return cleanedResponse;
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        _logger.LogError(ex, "Error streaming agent response");
    //        yield return $"Error: {ex.Message}";
    //    }
    //}


    /// <summary>
    /// Streams agent conversation responses with optimized performance
    /// </summary>
    /// <param name="userMessage">The message from the user</param>
    /// <param name="textReturnType">The desired return format</param>
    /// <returns>An async enumerable of text chunks</returns>
    //[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
    public async IAsyncEnumerable<string> StreamAgentConversation(
    string userMessage,
    TextReturnType textReturnType)

    {
        // Pre-allocate thread
        ChatHistoryAgentThread agentThread = new();

        // Add format-specific instructions only once at the end of the message
        // to avoid string concatenations during processing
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
        }

        // Create message and invoke agent (reuse same message object)
        var message = new ChatMessageContent(AuthorRole.User, userMessage);

        // Cache these strings to avoid allocations in the loop
        var htmlInstructions = ADD_HTML_INSTRUCTIONS;
        var textInstructions = ADD_TEXT_INSTRUCTIONS;
        var rtfInstructions = ADD_RTF_INSTRUCTIONS;

        // Use ConfigureAwait(false) to avoid thread context switches
        // This allows the method to continue on any available thread pool thread
        await foreach (var response in _agent.InvokeAsync(message, agentThread).ConfigureAwait(false))
        {
            if (response?.Message.Content is { Length: > 0 } content)
            {
                // Perform replacements only if necessary (check contains first to avoid unnecessary string operations)
                var cleanedResponse = content;

                if (content.Contains("||****"))
                {
                    cleanedResponse = content
                        .Replace(htmlInstructions, string.Empty)
                        .Replace(textInstructions, string.Empty)
                        .Replace(rtfInstructions, string.Empty);
                }

                yield return cleanedResponse;
            }
        }
    }


    public async Task<string> RunAgentConversation(string userMessage, TextReturnType textReturnType)
    {
        var messageBuilder = new StringBuilder();
        ChatHistoryAgentThread agentThread = new();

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

        var message = new ChatMessageContent(AuthorRole.User, userMessage);
        await foreach (ChatMessageContent response in _agent.InvokeAsync(message, agentThread))
        {
            // Display response.
            messageBuilder.Append(response.Content);
        }

        return messageBuilder.ToString()
            .Replace(ADD_HTML_INSTRUCTIONS, "")
            .Replace(ADD_TEXT_INSTRUCTIONS, "")
            .Replace(ADD_RTF_INSTRUCTIONS, "");
    }
}
