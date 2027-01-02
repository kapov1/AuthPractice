using Auth.Application.Abstractions;
using Auth.Application.Common.Results;
using Auth.Application.DTOs;
using Auth.Domain.Validations;

namespace Auth.Application.Services;

public class UserService(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IUserService
{
    public async Task<Result> ChangeEmailAsync(int id, string email, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (user.Email == email)
        {
            return Result.Success();
        }

        if (!UserValidation.IsValidEmail(email))
        {
            return Result.Failure(ErrorType.Validation);
        }

        if (await userRepository.GetByEmailAsync(email, cancellationToken) is not null)
        {
            return Result.Failure(ErrorType.Conflict);
        }

        user.ChangeEmail(email);

        var saveChangesResult = await userRepository.SaveChangesAsync(cancellationToken);
        if (saveChangesResult.IsFailure && saveChangesResult.ErrorType == ErrorType.Conflict)
        {
            return Result.Failure(saveChangesResult.ErrorType);
        }

        return Result.Success();
    }

    public async Task<Result> ChangePasswordAsync(int id, ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        if (!UserValidation.IsValidPassword(request.NewPassword))
        {
            return Result.Failure(ErrorType.Validation);
        }

        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return Result.Failure(ErrorType.Unauthenticated);
        }

        var newPasswordHash = passwordHasher.Hash(request.NewPassword);
        user.ChangePasswordHash(newPasswordHash);
        await userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ChangeProfileAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        if (!UserValidation.IsValidName(request.Name)
            || !UserValidation.IsValidAge(request.Age)
            || !UserValidation.IsValidDescription(request.Description))
        {
            return Result.Failure(ErrorType.Validation);
        }

        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        user.ChangeName(request.Name);
        user.ChangeAge(request.Age);
        user.ChangeDescription(request.Description);

        await userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ChangeUsernameAsync(int id, string username, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (user.Username == username)
        {
            return Result.Success();
        }

        if (!UserValidation.IsValidUsername(username))
        {
            return Result.Failure(ErrorType.Validation);
        }

        if (await userRepository.GetByUsernameAsync(username, cancellationToken) is not null)
        {
            return Result.Failure(ErrorType.Conflict);
        }

        user.ChangeUsername(username);

        var saveChangesResult = await userRepository.SaveChangesAsync(cancellationToken);
        if (saveChangesResult.IsFailure && saveChangesResult.ErrorType == ErrorType.Conflict)
        {
            return Result.Failure(saveChangesResult.ErrorType);
        }

        return Result.Success();
    }

    public async Task<Result> DeleteAccountAsync(int id, DeleteAccountRequest request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result.Failure(ErrorType.Unauthenticated);
        }

        await userRepository.DeleteAsync(user, cancellationToken);

        var saveChangesResult = await userRepository.SaveChangesAsync(cancellationToken);
        if (saveChangesResult.IsFailure && saveChangesResult.ErrorType == ErrorType.ConcurrencyConflict)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        return Result.Success();
    }

    public async Task<Result<UserResponse>> GetUserAsync(int id, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(id, cancellationToken);

        if (user is null)
        {
            return Result<UserResponse>.Failure(ErrorType.NotFound);
        }

        return Result<UserResponse>.Success(new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Roles = user.Roles.ToArray(),
            Name = user.Name,
            Email = user.Email,
            Description = user.Description,
            Age = user.Age,
            CreatedAt = user.CreatedAt
        });
    }
}
