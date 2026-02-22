using QualityManagement.Application.DTOs;
using QualityManagement.Application.Interfaces;

namespace QualityManagement.Application.Services;

public class LoginUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtGenerator;

    public LoginUserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtGenerator = jwtGenerator;
    }

    public async Task<string?> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user == null)
            return null;

        // var hashed = _passwordHasher.Hash(request.Password);

        // if (hashed != user.PasswordHash)
        //     throw new Exception("Invalid credentials");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return null;

        return _jwtGenerator.GenerateToken(user);
    }
}

// User created before PBKDF2 {
//   "email": "test@quality.com",
//   "password": "secret123"
// }

// User created after PBKDF2 {
//   "email": "anmolsri@gmail.com",
//   "password": "Password@123"
// }

// 🧠 Important Architecture Principle
// Application layer should not decide HTTP behavior.