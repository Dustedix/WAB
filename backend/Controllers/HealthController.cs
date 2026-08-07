using Microsoft.AspNetCore.Mvc;

namespace WAB.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new
        {
            Status = "Healthy",
            Service = "WAB.Backend API",
            Timestamp = DateTime.UtcNow
        });
    }
}
