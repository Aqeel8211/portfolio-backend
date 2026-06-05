using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PortfolioBackend.Models;
using PortfolioBackend.Services;
using System;
using System.Threading.Tasks;

namespace PortfolioBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowFrontend")]
    public class ChatbotController : ControllerBase
    {
        private readonly IDialogflowService _dialogflowService;
        private readonly ILogger<ChatbotController> _logger;

        public ChatbotController(IDialogflowService dialogflowService, ILogger<ChatbotController> logger)
        {
            _dialogflowService = dialogflowService;
            _logger = logger;
        }

        [HttpPost("chat")]
        public async Task<ActionResult<ChatResponse>> Chat([FromBody] ChatRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Message))
                {
                    return BadRequest(new ChatResponse
                    {
                        Success = false,
                        Error = "Message cannot be empty"
                    });
                }

                // Generate session ID if not provided
                var sessionId = string.IsNullOrEmpty(request.SessionId)
                    ? Guid.NewGuid().ToString()
                    : request.SessionId;

                var response = await _dialogflowService.GetResponseAsync(request.Message, sessionId);

                // Add session ID to response for client to maintain conversation
                Response.Headers.Add("X-Session-Id", sessionId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing chat message");
                return StatusCode(500, new ChatResponse
                {
                    Success = false,
                    Error = "An error occurred processing your message"
                });
            }
        }

        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok(new { status = "Chatbot API is running" });
        }
    }
}