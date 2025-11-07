using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.EntryPoints.Controllers
{
    [ApiController]
    [Route("api/agent/sk/moa")]
    [AllowAnonymous]  // Explicitly allow anonymous access to all endpoints in this controller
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
        [AllowAnonymous]
        public async Task StreamResponse(CancellationToken cancellationToken)
        {
            // Read the request efficiently with minimal allocations
            string message;
            if (Request.ContentLength < 8192) // Small requests
            {
                using var reader = new StreamReader(Request.Body, leaveOpen: true);
                message = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
            }
            else // Large requests - use pipeline for efficiency
            {
                using var ms = new MemoryStream();
                await Request.Body.CopyToAsync(ms, cancellationToken).ConfigureAwait(false);
                ms.Position = 0;
                using var reader = new StreamReader(ms);
                message = await reader.ReadToEndAsync().ConfigureAwait(false);
            }

            // Set up streaming response
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");
            Response.StatusCode = 200;

            // Get return type from header
            TextReturnType textReturnType = GetTextReturnTypeFromHeaders(Request.Headers);

            try
            {
                // Stream responses with custom parameters, using cancellation token
                await foreach (var chunk in _agentService.StreamAgentConversation(message, textReturnType, cancellationToken).ConfigureAwait(false))
                {
                    // Check cancellation between chunks
                    cancellationToken.ThrowIfCancellationRequested();
                    
                    await Response.WriteAsync(chunk, cancellationToken).ConfigureAwait(false);
                    await Response.Body.FlushAsync(cancellationToken).ConfigureAwait(false);
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Stream request was cancelled by client");
                // Don't throw - this is expected when client disconnects
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error streaming response");
                if (!Response.HasStarted)
                {
                    Response.StatusCode = 500;
                    await Response.WriteAsync($"Error: {ex.Message}", cancellationToken).ConfigureAwait(false);
                }
            }
        }

        [HttpPost(Name = "RunAgentConversationSK")]
        [AllowAnonymous]
        [Consumes("text/plain")]
        [RequestSizeLimit(100 * 1024 * 1024)] // 100MB limit
        [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024)]
        [RequestTimeout(60 * 3)] // 3 minutes in seconds
        public async Task<IActionResult> Post(CancellationToken cancellationToken)
        {
            // Read the request body efficiently
            string message;
            using (var reader = new StreamReader(Request.Body))
            {
                message = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
            }

            if (string.IsNullOrEmpty(message))
            {
                return BadRequest("Message cannot be empty");
            }

            // Get return type from header
            TextReturnType textReturnType = GetTextReturnTypeFromHeaders(Request.Headers);

            _logger.LogInformation("Processing agent conversation with message length: {MessageLength} characters",
                message.Length);

            try
            {
                string response = await _agentService.RunAgentConversation(message, textReturnType).ConfigureAwait(false);
                
                // Set appropriate content type based on the requested return type
                return textReturnType switch
                {
                    TextReturnType.RTF => Content(response, "application/rtf"),
                    TextReturnType.HTML => Content(response, "text/html"),
                    _ => Content(response, "text/plain")
                };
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
