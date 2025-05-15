using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.EntryPoints.Controllers
{
    [ApiController]
    [Route("api/agent/sk")]
    public class TsaStyleGuideSemanticKernelController : ControllerBase
    {

        private readonly ILogger<TsaStyleGuideController> _logger;
        private readonly TsaAgentServiceSemanticKernel _agentService;

        public TsaStyleGuideSemanticKernelController(ILogger<TsaStyleGuideController> logger, TsaAgentServiceSemanticKernel agentService)
        {
            _logger = logger;
            _agentService = agentService;
        }

        [HttpPost("stream", Name = "StreamAgentConversation")]
        public async Task StreamResponse()
        {
            // Read the request
            using var reader = new StreamReader(Request.Body);
            string message = await reader.ReadToEndAsync();

            // Set up streaming response
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            // Get return type
            if (!Request.Headers.TryGetValue("Text-Return-Type", out var textReturnTypeHeader) ||
                !Enum.TryParse<TextReturnType>(textReturnTypeHeader, true, out var textReturnType))
            {
                textReturnType = TextReturnType.TEXT;
            }

            // Get optional generation parameters
            float temperature = 0.3f;  // Default
            float topP = 0.2f;         // Default
            int? maxTokens = null;     // Default (no limit)

            if (Request.Headers.TryGetValue("Temperature", out var tempHeader) &&
                float.TryParse(tempHeader, out var tempValue))
            {
                temperature = Math.Clamp(tempValue, 0.0f, 1.0f);
            }

            if (Request.Headers.TryGetValue("TopP", out var topPHeader) &&
                float.TryParse(topPHeader, out var topPValue))
            {
                topP = Math.Clamp(topPValue, 0.0f, 1.0f);
            }

            if (Request.Headers.TryGetValue("MaxTokens", out var maxTokensHeader) &&
                int.TryParse(maxTokensHeader, out var maxTokensValue))
            {
                maxTokens = maxTokensValue;
            }

            // Get streaming responses with custom parameters
            await foreach (var chunk in _agentService.StreamAgentConversation(message, textReturnType))
            {
                await Response.WriteAsync($"{chunk}");
                await Response.Body.FlushAsync();
            }
        }

        [HttpPost(Name = "RunAgentConversationSK")]
        [Consumes("text/plain")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100MB limit
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
        [RequestTimeout(60 * 3)] // 3 minutes in seconds
        public async Task<IActionResult> Post()
        {
            // Read the raw text from the request body
            using var reader = new StreamReader(Request.Body);
            string message = await reader.ReadToEndAsync();

            if (string.IsNullOrEmpty(message))
            {
                return BadRequest("Message cannot be empty");
            }

            // Retrieve the TextReturnType from the header
            if (!Request.Headers.TryGetValue("Text-Return-Type", out var textReturnTypeHeader))
            {
                return BadRequest("TextReturnType header is missing");
            }

            // Parse the TextReturnType from the header
            if (!Enum.TryParse<TextReturnType>(textReturnTypeHeader, true, out var textReturnType))
            {
                return BadRequest("Invalid Text-Return-Type value in the header");
            }

            _logger.LogInformation("Processing agent conversation with message: {MessagePreview}",
                message.Length > 20 ? message.Substring(0, 20) + "..." : message);


            try
            {
                string response = await _agentService.RunAgentConversation(message, textReturnType);
                // Set appropriate content type based on the requested return type
                switch (textReturnType)
                {
                    case TextReturnType.RTF:
                        // For RTF responses
                        return Content(response, "application/rtf");

                    case TextReturnType.HTML:
                        // For HTML responses
                        return Content(response, "text/html");

                    case TextReturnType.TEXT:
                    default:
                        return Content(response, "text/plain");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running agent conversation");
                return StatusCode(500, "An error occurred while processing the request");
            }
        }
    }
}
