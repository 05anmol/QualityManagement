using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QualityManagement.API.Controllers;

[ApiController]
[Route("api/secure")]
public class SecureController : ControllerBase
{
    [HttpGet("data")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetSecureData()
    {
        return Ok("This is protected data 🔐");
    }
}