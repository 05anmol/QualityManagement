using Microsoft.AspNetCore.Mvc;
using QualityManagement.API.Models;
using QualityManagement.Application.DTOs;
using QualityManagement.Application.Services;
using QualityManagement.Infrastructure.Persistence;

namespace QualityManagement.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterUserService _service;
    private readonly LoginUserService _loginService;

    public AuthController(RegisterUserService service, LoginUserService loginService)
    {
        _service = service;
        _loginService = loginService;
    }
    // Controller implementation goes here
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok("Quality Management API is running 🚀");
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        await _service.RegisterAsync(request);
        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var token = await _loginService.LoginAsync(request);

        if (token == null)
        {
            return Unauthorized(new ApiErrorResponse
            {
                Message = "Invalid email or password"
            });
            // Authentication failures are handled with a generic response to prevent user enumeration attacks. 
            // Business logic returns success or failure, while the API layer maps that to appropriate HTTP status codes.
            // Exceptions are for bugs, not business decisions.
        }
        return Ok(new { Token = token });
    }

}

// HTTP Request
//    ↓
// Controller asks for DbContext
//    ↓
// DI container creates DbContext
//    ↓
// EF Core opens DB connection
//    ↓
// You query/save data
//    ↓
// Request ends
//    ↓
// DbContext disposed
