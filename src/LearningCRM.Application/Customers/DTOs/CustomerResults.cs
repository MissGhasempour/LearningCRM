#region Customer Operation Results
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.Customers.DTOs;

public enum CustomerWriteStatus
{
    Success,
    NotFound,
    DuplicatePhoneNumber,
    InvalidIsActive
}

public sealed record CustomerWriteResult(CustomerWriteStatus Status, Customer? Customer = null);

public sealed record CustomerPageDto(
    IReadOnlyList<Customer> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record CustomerPageResult(CustomerPageDto? Data, string? ErrorMessage = null);
#endregion
