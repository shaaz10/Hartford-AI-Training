using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using Sk_demo.Services;

namespace Sk_demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GrokController : ControllerBase
    {
        private readonly IGrokService _grokService;

        public GrokController(IGrokService grokService)
        {
            _grokService = grokService;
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
                var responseText = await _grokService.GenerateContentAsync(request.Message);
                return Ok(new ChatResponse { Response = responseText });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
