using Auth.Application.Common.Results;
using Auth.Application.DTOs;

namespace Auth.Application.Services;

public interface IAdminUserService
{
    Task<Result> DeleteAccountAsync(int adminId, int accountId, CancellationToken cancellationToken);

    Task<PagedResponse<UserResponse>> GetPagedUsersAsync(PagedRequest request, CancellationToken cancellationToken);

    Task<Result> RemoveRoleAsync(int adminId, int userId, string role, CancellationToken cancellationToken);

    Task<Result> AddRoleAsync(int adminId, int userId, string role, CancellationToken cancellationToken);

    Task<Result<UserResponse>> ChangeProfileAsync(int adminId, int userId, UpdateUserRequest request, CancellationToken cancellationToken);

}
