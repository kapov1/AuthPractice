using System.ComponentModel;
using System.Linq.Expressions;
using Auth.Application.Abstractions;
using Auth.Application.Common.Enums;
using Auth.Application.Common.Results;
using Auth.Application.DTOs;
using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Auth.Infrastructure.Persistence;

public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await dbContext.Users.AddAsync(user, cancellationToken);
    }

    public Task DeleteAsync(User user, CancellationToken cancellationToken)
    {
        dbContext.Users.Remove(user);

        return Task.CompletedTask;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return await dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task<PagedResponse<User>> GetPagedAsync(PagedRequest request, CancellationToken cancellationToken)
    {
        ValidatePagedRequest(request);

        var query = dbContext.Users.AsNoTracking();
        var sortedQuery = ApplySorting(query, request.SortBy, request.SortDirection);

        var totalCount = await sortedQuery.CountAsync(cancellationToken);

        var pagedUsers = await sortedQuery
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<User>
        {
            Values = pagedUsers,
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount
        };
    }   

    public async Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken)
    {
        try
        {
            return Result<int>.Success(await dbContext.SaveChangesAsync(cancellationToken));
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            return Result<int>.Failure(ErrorType.Conflict);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result<int>.Failure(ErrorType.ConcurrencyConflict);
        }
    }

    private static IQueryable<User> ApplySorting(IQueryable<User> query, UserSortBy[] sortBy, ListSortDirection sortDirection)
    {
        if (sortBy.Length == 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sortBy),
                sortBy,
                "List of sort values must not be empty.");
        }

        var isAscending = sortDirection == ListSortDirection.Ascending;

        var sortedQuery = isAscending
            ? query.OrderBy(GetSortExpression(sortBy[0]))
            : query.OrderByDescending(GetSortExpression(sortBy[0]));

        for (int i = 1; i < sortBy.Length; i++)
        {
            sortedQuery = isAscending
                ? sortedQuery.ThenBy(GetSortExpression(sortBy[i]))
                : sortedQuery.ThenByDescending(GetSortExpression(sortBy[i]));
        }

        return sortedQuery;
    }

    private static Expression<Func<User, object>> GetSortExpression(UserSortBy sortBy)
    {
        return sortBy switch
        {
            UserSortBy.Name => u => u.Name,
            UserSortBy.Age => u => u.Age,
            UserSortBy.CreatedAt => u => u.CreatedAt,
            _ => u => u.CreatedAt
        };
    }

    private static void ValidatePagedRequest(PagedRequest request)
    {
        if (request.Page <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.Page),
                request.Page,
                "The page must be positive");
        }

        if (request.PageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.PageSize),
                request.PageSize,
                "The page size must be positive");
        } 
    }
}
