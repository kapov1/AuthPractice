using Auth.Domain.Entities;

namespace Auth.Application.Abstractions;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}
