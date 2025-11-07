using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using static TsaStyleGuide.Models.TypesAndConstants;

namespace TsaStyleGuide.EntryPoints.Controllers
{
    [ApiController]
    [Route("api/agent/sk/roi2")]
    [AllowAnonymous]  // Explicitly allow anonymous access to all endpoints in this controller
    public class TsaStyleGuideRoi2SemanticKernelController : ControllerBase
    {
        private readonly ILogger<TsaStyleGuideController> _logger;
        private readonly TsaAgentServiceRoi2SemanticKernel _agentService;

        public TsaStyleGuideRoi2SemanticKernelController(ILogger<TsaStyleGuideController> logger, TsaAgentServiceRoi2SemanticKernel agentService)
        {
            _logger = logger;
            _agentService = agentService;
        }

        [HttpPost("stream", Name = "StreamAgentConversationRoi2")]
        [AllowAnonymous]  // Explicitly allow anonymous access to this endpoint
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
