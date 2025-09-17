using Microsoft.AspNetCore.Mvc;

namespace SlackCopilotRelay.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { 
                Status = "Healthy", 
                Timestamp = DateTime.UtcNow,
                Service = "SlackCopilotRelay",
                Version = "1.0.0"
            });
        }

        [HttpGet("detailed")]
        public IActionResult GetDetailed()
        {
            return Ok(new { 
                Status = "Healthy", 
                Timestamp = DateTime.UtcNow,
                Service = "SlackCopilotRelay",
                Version = "1.0.0",
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown",
                MachineName = Environment.MachineName
            });
        }
    }
}
