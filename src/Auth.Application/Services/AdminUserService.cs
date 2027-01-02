using Auth.Application.Abstractions;
using Auth.Application.Common.Results;
using Auth.Application.DTOs;
using Auth.Domain.Constants;
using Auth.Domain.Entities;
using Auth.Domain.Validations;

namespace Auth.Application.Services;

public class AdminUserService(IUserRepository userRepository) : IAdminUserService
{
    public async Task<Result> AddRoleAsync(int adminId, int userId, string role, CancellationToken cancellationToken)
    {
        if (adminId == userId)
        {
            return Result.Failure(ErrorType.Validation);
        }

        if (role == UserRoles.User || !UserValidation.IsValidRole(role))
        {
            return Result.Failure(ErrorType.Validation);
        }

        var adminValidationResult = await AdimnValidate(adminId, cancellationToken);
        if (adminValidationResult.IsFailure)
        {
            return Result.Failure(adminValidationResult.ErrorType);
        }

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if(user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (user.HasRole(role))
        {
            return Result.Failure(ErrorType.Conflict);
        }
    
        user.AddRole(role);
        await userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<UserResponse>> ChangeProfileAsync(int adminId, int userId, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        if (!UserValidation.IsValidAge(request.Age)
            || !UserValidation.IsValidName(request.Name)
            || !UserValidation.IsValidDescription(request.Description))
        {
            return Result<UserResponse>.Failure(ErrorType.Validation);
        }

        var adminValidationResult = await AdimnValidate(adminId, cancellationToken);
        if (adminValidationResult.IsFailure)
        {
            return Result<UserResponse>.Failure(adminValidationResult.ErrorType);
        }

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if(user is null)
        {
            return Result<UserResponse>.Failure(ErrorType.NotFound);
        }

        user.ChangeAge(request.Age);
        user.ChangeName(request.Name);
        user.ChangeDescription(request.Description);

        await userRepository.SaveChangesAsync(cancellationToken);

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

    public async Task<Result> DeleteAccountAsync(int adminId, int accountId, CancellationToken cancellationToken)
    {
        if (adminId == accountId)
        {
            return Result.Failure(ErrorType.Validation);
        }

        var adminValidationResult = await AdimnValidate(adminId, cancellationToken);
        if (adminValidationResult.IsFailure)
        {
            return Result.Failure(adminValidationResult.ErrorType);
        }

        var account = await userRepository.GetByIdAsync(accountId, cancellationToken);
        if(account is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        await userRepository.DeleteAsync(account, cancellationToken);
        
        var saveChangesResult = await userRepository.SaveChangesAsync(cancellationToken);
        if (saveChangesResult.IsFailure && saveChangesResult.ErrorType == ErrorType.ConcurrencyConflict)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        return Result.Success();
    }

    public async Task<PagedResponse<UserResponse>> GetPagedUsersAsync(PagedRequest request, CancellationToken cancellationToken)
    {
        var pagedUsers = await userRepository.GetPagedAsync(request, cancellationToken);

        var userResponses = pagedUsers.Values
            .Select(u => new UserResponse {
                Id = u.Id,
                Username = u.Username,
                Roles = u.Roles.ToArray(),
                Name = u.Name,
                Email = u.Email,
                Description = u.Description,
                Age = u.Age,
                CreatedAt = u.CreatedAt})
            .ToList();
        
        return new PagedResponse<UserResponse>
        {
            Values = userResponses,
            Page = pagedUsers.Page,
            PageSize = pagedUsers.PageSize,
            TotalCount = pagedUsers.TotalCount
        };
    }

    public async Task<Result> RemoveRoleAsync(int adminId, int userId, string role, CancellationToken cancellationToken)
    {
        if (adminId == userId)
        {
            return Result.Failure(ErrorType.Validation);
        }

        if (role == UserRoles.User || !UserValidation.IsValidRole(role))
        {
            return Result.Failure(ErrorType.Validation);
        }

        var adminValidationResult = await AdimnValidate(adminId, cancellationToken);
        if (adminValidationResult.IsFailure)
        {
            return Result.Failure(adminValidationResult.ErrorType);
        }

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);
        if(user is null)
        {
            return Result.Failure(ErrorType.NotFound);
        }

        if (!user.HasRole(role))
        {
            return Result.Failure(ErrorType.Validation);
        }
    
        user.RemoveRole(role);
        await userRepository.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<Result<User>> AdimnValidate(int adminId, CancellationToken cancellationToken)
    {
        var admin = await userRepository.GetByIdAsync(adminId, cancellationToken);
        if (admin is null)
        {
            return Result<User>.Failure(ErrorType.NotFound);        
        }
        if (!admin.HasRole(UserRoles.Admin))
        {
            return Result<User>.Failure(ErrorType.Validation);
        }

        return Result<User>.Success(admin);
    }
}
