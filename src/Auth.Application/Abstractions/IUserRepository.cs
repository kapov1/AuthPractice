using Auth.Application.Common.Results;
using Auth.Application.DTOs;
using Auth.Domain.Entities;

namespace Auth.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<PagedResponse<User>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken);
    
    Task AddAsync(User user, CancellationToken cancellationToken);

    Task DeleteAsync(User user, CancellationToken cancellationToken);

    Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken);
}
