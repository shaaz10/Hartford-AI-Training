using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Sk_demo.Services;

namespace Sk_demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
        {
            _chatService = chatService;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ChatRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            try
            {
                var responseText = await _chatService.GenerateContentAsync(request.Message);
                return Ok(new ChatResponse { Response = responseText });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }

    public class ChatRequest
    {
        public string? Message { get; set; }
    }

    public class ChatResponse
    {
        public string? Response { get; set; }
    }
}
