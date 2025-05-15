using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using TsaStyleGuide.Services;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.EntryPoints.Controllers
{
    [ApiController]
    [Route("api/agent/aif")]
    public class TsaStyleGuideController : ControllerBase
    {
        private readonly ILogger<TsaStyleGuideController> _logger;
        private readonly TsaAgentService _agentService;
      
        public TsaStyleGuideController(
            ILogger<TsaStyleGuideController> logger, 
            TsaAgentService agentService)
        {
            _logger = logger;
            _agentService = agentService;
        }

        [HttpPost(Name = "RunAgentConversation")]
        [Consumes("text/plain")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100MB limit
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
        [RequestTimeout(60 * 3)] // 3 minutes in seconds
        public async Task<IActionResult> Post(CancellationToken cancellationToken)
        {
            // Read the request body efficiently
            string message;
            using (var reader = new StreamReader(Request.Body, leaveOpen: true))
            {
                message = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
            }

            if (string.IsNullOrEmpty(message))
            {
                return BadRequest("Message cannot be empty");
            }

            // Get return type from header with helper method
            TextReturnType textReturnType = GetTextReturnTypeFromHeaders(Request.Headers);

            _logger.LogInformation("Processing agent conversation with message length: {MessageLength} characters",
                message.Length);

            try
            {
                // Use Task.Run to offload this potentially long-running operation
                // which allows the ASP.NET thread to be released back to the pool
                string response = await Task.Run(() => 
                    _agentService.RunAgentConversation(message, textReturnType), 
                    cancellationToken).ConfigureAwait(false);
                
                // Set response content type based on return type
                string contentType = textReturnType switch
                {
                    TextReturnType.RTF => "application/rtf",
                    TextReturnType.HTML => "text/html",
                    _ => "text/plain"
                };
                
                return Content(response, contentType);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Request was cancelled by client");
                return StatusCode(499, "Client closed request"); // Non-standard code for client closed request
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running agent conversation");
                return StatusCode(500, "An error occurred while processing the request");
            }
        }
        
        private static TextReturnType GetTextReturnTypeFromHeaders(IHeaderDictionary headers)
        {
            if (!headers.TryGetValue("Text-Return-Type", out var textReturnTypeHeader) ||
                !Enum.TryParse<TextReturnType>(textReturnTypeHeader, true, out var textReturnType))
            {
                textReturnType = TextReturnType.TEXT;
            }
            
            return textReturnType;
        }
    }
}
