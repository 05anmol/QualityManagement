using QualityManagement.Domain.Entities;

namespace QualityManagement.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}