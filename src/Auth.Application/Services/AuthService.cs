using Auth.Application.Abstractions;
using Auth.Application.Common.Results;
using Auth.Application.DTOs;
using Auth.Domain.Entities;

namespace Auth.Application.Services;

public class AuthService(
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator tokenGenerator,
    IUserRepository userRepository) : IAuthService
{
    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null)
        {
            return Result<AuthResponse>.Failure(ErrorType.Unauthenticated);
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<AuthResponse>.Failure(ErrorType.Unauthenticated);
        }

        var token = tokenGenerator.Generate(user);

        return Result<AuthResponse>.Success(new AuthResponse { Token = token });
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await CheckConflictsAsync(request, cancellationToken);
        if (validationResult is not ErrorType.None)
        {
            return Result<AuthResponse>.Failure(validationResult);
        }

        User user = new(
            username: request.Username,
            passwordHash: passwordHasher.Hash(request.Password),
            name: request.Name,
            email: request.Email,
            age: request.Age,
            description: request.Description);

        await userRepository.AddAsync(user, cancellationToken);
        
        var saveChangesResult = await userRepository.SaveChangesAsync(cancellationToken);
        if (saveChangesResult.IsFailure)
        {
            return Result<AuthResponse>.Failure(saveChangesResult.ErrorType);
        }

        var token = tokenGenerator.Generate(user);

        return Result<AuthResponse>.Success(new AuthResponse { Token = token });
        }

    private async Task<ErrorType> CheckConflictsAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetByUsernameAsync(request.Username, cancellationToken) is not null
            || await userRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
        {
            return ErrorType.Conflict;
        }

        return ErrorType.None;
    }

}
