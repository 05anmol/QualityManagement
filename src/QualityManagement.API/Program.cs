using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QualityManagement.Application.Interfaces;
using QualityManagement.Application.Services;
using QualityManagement.Infrastructure.Persistence;
using QualityManagement.Infrastructure.Repositories;
using QualityManagement.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation.AspNetCore;
using QualityManagement.API.Validators;
using FluentValidation;
using QualityManagement.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
 options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<RegisterUserService>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<LoginUserService>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});
// JWT Authentication Flow:
// Request comes in
//  → Extract token
//  → Validate signature
//  → Validate expiry
//  → Validate issuer/audience
//  → Create User Identity
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
// " ABove line means Hey .NET, find the DLL where this class lives,
//          then scan ALL validators in that DLL"


// No controller code executed
// ✔ No DB hit
// ✔ Frontend gets structured feedback    

// Example->
// {
//   "email": "abc",
//   "password": "1"
// }
// Response: 400 Bad Request

// 🧠 Why 400 Is Correct
// Request is malformed
// Client sent invalid data
// Authentication was not even attempted

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
    policy =>
    {
        policy.
             WithOrigins("http://localhost:5173")
             .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
// The browser sends an OPTIONS preflight request for CORS. 
// The backend must explicitly allow it. Postman bypasses CORS, which is why it worked there.

builder.WebHost.UseUrls("http://+:8080");
// For docker
// Containers don’t use localhost
// + means accept traffic from container network

var app = builder.Build();

// Configure middleware
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

// HTTPS
// GlobalExceptionMiddleware
// Authentication
// Authorization
// Controllers

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors("AllowFrontend");
//Browser
//  ├── OPTIONS (preflight)
//  │     ↳ checks permissions
//  └── POST (actual login)

app.UseAuthentication();
// Who are you?

app.UseAuthorization();
// What are you allowed to do?

app.MapControllers();

app.Run();

// Authentication builds User

// Authorization checks User

// Controllers rely on User

//JWT-->

// Request comes in
//  → Authorization: Bearer <token>
//  → Middleware extracts token
//  → Header decoded
//  → Payload decoded
//  → Signature validated using secret key
//  → exp checked
//  → issuer/audience checked
//  → Claims loaded into HttpContext.User

// ❌ JWT is encrypted → FALSE
// ❌ JWT means secure by default → FALSE
// ❌ JWT replaces authorization logic → FALSE
// ❌ JWT eliminates need for HTTPS → FALSE

// JWT is a tool, not magic.
// HEADER.PAYLOAD.SIGNATURE
// JWT is a signed identity document, not a session.
// Identity is trusted via signature
// Authorization via claims
// Validity via expiry
// Security via correct usage

// “JWT is a stateless authentication mechanism where user identity and authorization data are embedded as claims in a signed token. 
// The server validates the token’s signature, issuer, audience, and expiry on each request without maintaining server-side session state.”