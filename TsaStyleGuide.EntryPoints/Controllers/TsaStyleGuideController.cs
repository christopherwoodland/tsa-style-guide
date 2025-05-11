using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using TsaStyleGuide.Services;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.EntryPoints.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TsaStyleGuideController : ControllerBase
    {

        private readonly ILogger<TsaStyleGuideController> _logger;
        private readonly TsaAgentService _agentService;
        private readonly TsaAgentServiceSK _agentServiceSK;

        public TsaStyleGuideController(ILogger<TsaStyleGuideController> logger, 
            TsaAgentService agentService, TsaAgentServiceSK agentServiceSK)
        {
            _logger = logger;
            _agentService = agentService;
            _agentServiceSK = agentServiceSK;
        }

        [HttpPost(Name = "RunAgentConversation")]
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
            if (!Request.Headers.TryGetValue("TextReturnType", out var textReturnTypeHeader))
            {
                return BadRequest("TextReturnType header is missing");
            }

            // Parse the TextReturnType from the header
            if (!Enum.TryParse<TextReturnType>(textReturnTypeHeader, true, out var textReturnType))
            {
                return BadRequest("Invalid TextReturnType value in the header");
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
