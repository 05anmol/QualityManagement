using FluentValidation;
using QualityManagement.Application.DTOs;

namespace QualityManagement.API.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is invalid");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");
    }
}
// FluentValidation is a library that lets you express validation rules declaratively, close to your DTOs.
// Saves unnecessary DB calls
// Saves unnecessary logs
// Saves creating undefined behavior
// Saves making frontend validation harder

// 🧠 Where Validation SHOULD Live (Important)
// ❌ Controller
// ❌ Domain entity
// ❌ Infrastructure
// ✅ Application boundary
// This is where:
// External data enters your system
// Business rules begin
// That’s why we’ll use FluentValidation.

// Input validation is handled at the API boundary using FluentValidation. 
// Invalid requests are rejected with 400 responses before business logic executes, keeping controllers clean and preventing invalid data from entering the system.

// Client Input
//  → Validation
//  → Business Logic
//  → Infrastructure