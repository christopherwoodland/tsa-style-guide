using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using static TsaStyleGuide.Models.TypesAndConstants;
using System.Text;
using TsaStyleGuide.Services;
using Microsoft.SemanticKernel;

public class TsaAgentServiceSK
{
    private readonly ILogger<TsaAgentService> _logger;
    private readonly ChatCompletionAgent _agent;
    private const string ADD_HTML_INSTRUCTIONS = $"\n\n||****return the response as properly formed compliant HTML Always include the doctype declaration at the beginning of the HTML document." +
                    $"Use the <html> element with the appropriate lang attribute. Specify the character encoding within the <head> section. Ensure the <title> element contains relevant content." +
                    $"Ensure all HTML elements are properly nested and closed. Use consistent indentation to enhance readability. Ensure the HTML is accessible by using semantic elements and attributes." +
                    $"****||\n\n";
    private const string ADD_TEXT_INSTRUCTIONS = $"\n\n||****return the response as text****||\n\n";
    private const string ADD_RTF_INSTRUCTIONS = $"\n\n||****return the response in rtf format****||\n\n";

    public TsaAgentServiceSK(
        ILoggerFactory loggerFactory,
        ChatCompletionAgent agent)
    {
        _ = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        _ = agent ?? throw new ArgumentNullException(nameof(agent));

        _logger = loggerFactory.CreateLogger<TsaAgentService>();
        _agent = agent;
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
