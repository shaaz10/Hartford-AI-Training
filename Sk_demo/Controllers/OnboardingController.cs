using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Sk_demo.Models;
using Sk_demo.Services;

namespace Sk_demo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OnboardingController : ControllerBase
    {
        private readonly IOnboardingService _onboardingService;

        public OnboardingController(IOnboardingService onboardingService)
        {
            _onboardingService = onboardingService;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateSummary([FromBody] ClientProfile profile)
        {
            if (profile == null)
            {
                return BadRequest("Profile data is required.");
            }

            try
            {
                var summary = await _onboardingService.GenerateOnboardingSummaryAsync(profile);
                return Ok(new { Summary = summary });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
