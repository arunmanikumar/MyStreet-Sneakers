using MyStreet.Domain.Entities;

namespace MyStreet.Application.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}