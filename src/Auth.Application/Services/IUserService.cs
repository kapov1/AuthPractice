using Auth.Application.Common.Results;
using Auth.Application.DTOs;

namespace Auth.Application.Services;

public interface IUserService
{
    Task<Result> DeleteAccountAsync(int id, DeleteAccountRequest request, CancellationToken cancellationToken);

    Task<Result<UserResponse>> GetUserAsync(int id, CancellationToken cancellationToken);

    Task<Result> ChangeProfileAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken);

    Task<Result> ChangeUsernameAsync(int id, string username, CancellationToken cancellationToken);

    Task<Result> ChangeEmailAsync(int id, string email, CancellationToken cancellationToken);

    Task<Result> ChangePasswordAsync(int id, ChangePasswordRequest request, CancellationToken cancellationToken);
}
