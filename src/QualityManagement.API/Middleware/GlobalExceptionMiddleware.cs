using System.Net;
using System.Text.Json;
using QualityManagement.API.Models;

namespace QualityManagement.API.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    // “The next middleware in the pipeline”
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
            // Let request flow normally
            // Controllers, services, EF Core execute
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred");

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponse
            {
                Message = "An unexpected error occurred"
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            // Catches any unhandled exception
            // Prevents framework crash
            // Centralizes error handling

            // Important:
            // Client gets generic message
            // Logs contain real error
        }
    }
}

// “Global exception handling is implemented using custom middleware to catch unhandled exceptions across the request pipeline, 
// return consistent error responses, and log internal details without leaking sensitive information to clients.”

// ✅ Expected errors
// Validation failures → 400
// Login failure → 401
// Authorization failure → 403
// Handled before exception middleware.

// ❌ Unexpected errors
// NullReferenceException
// DB connection failure
// Bug in code
// Handled by GlobalExceptionMiddleware → 500

// Expected errors are part of business flow.
// Unexpected errors are bugs.