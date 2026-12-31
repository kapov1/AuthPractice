using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Auth.Application.Common.Enums;

namespace Auth.Application.DTOs;

public class PagedRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    [Required]
    [MinLength(1)]  
    public UserSortBy[] SortBy { get; set; } = [UserSortBy.CreatedAt];

    public ListSortDirection SortDirection { get; set; } = ListSortDirection.Descending;
}
