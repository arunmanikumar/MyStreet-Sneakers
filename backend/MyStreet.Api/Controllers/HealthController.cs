using Microsoft.AspNetCore.Mvc;

namespace MyStreet.Api.Controllers;

[ApiController]
[Route("api/test")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = "MyStreet Sneakers API",
            Status = "Running",
            Version = ".NET 10"
        });
    }
}