#region Customer Follow Up Application Service
using LearningCRM.Application.CustomerFollowUps.DTOs;
using LearningCRM.Application.CustomerFollowUps.Interfaces;
using LearningCRM.Domain.Entities;

namespace LearningCRM.Application.CustomerFollowUps.Services;

public sealed class CustomerFollowUpService(ICustomerFollowUpRepository repository)
    : ICustomerFollowUpService
{
    public async Task<FollowUpResult<List<CustomerFollowUp>>> GetAllAsync(
        int customerId, string? status, CancellationToken cancellationToken = default)
    {
        if (!await repository.CustomerExistsAsync(customerId, cancellationToken))
            return new(FollowUpResultStatus.NotFound, ErrorMessage: "مشتری پیدا نشد.");

        var filter = ParseFilter(status);
        if (filter is null)
            return new(FollowUpResultStatus.InvalidRequest, ErrorMessage: "فیلتر وضعیت معتبر نیست.");

        var items = await repository.GetAllAsync(customerId, filter.Value,
            DateTimeOffset.UtcNow, cancellationToken);
        return new(FollowUpResultStatus.Success, items);
    }

    public Task<CustomerFollowUp?> GetByIdAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(customerId, followUpId, cancellationToken);

    public async Task<FollowUpResult<CustomerFollowUp>> CreateAsync(int customerId,
        CreateCustomerFollowUpRequest request, CancellationToken cancellationToken = default)
    {
        if (!await repository.CustomerExistsAsync(customerId, cancellationToken))
            return new(FollowUpResultStatus.NotFound, ErrorMessage: "مشتری پیدا نشد.");

        var error = Validate(request.Title, request.Description, request.DueAt, isUpdate: false);
        if (error is not null)
            return new(FollowUpResultStatus.InvalidRequest, ErrorMessage: error);

        var followUp = new CustomerFollowUp
        {
            CustomerId = customerId,
            Title = request.Title.Trim(),
            Description = NormalizeDescription(request.Description),
            DueAt = request.DueAt!.Value.ToUniversalTime(),
            IsCompleted = false,
            CreatedAt = DateTimeOffset.UtcNow
        };

        repository.Add(followUp);
        await repository.SaveChangesAsync(cancellationToken);
        return new(FollowUpResultStatus.Success, followUp);
    }

    public async Task<FollowUpResult<CustomerFollowUp>> UpdateAsync(
        int customerId, int followUpId, UpdateCustomerFollowUpRequest request,
        CancellationToken cancellationToken = default)
    {
        var followUp = await repository.GetForWriteAsync(customerId, followUpId, cancellationToken);
        if (followUp is null)
            return new(FollowUpResultStatus.NotFound, ErrorMessage: "پیگیری پیدا نشد.");

        var error = Validate(request.Title, request.Description, request.DueAt, isUpdate: true);
        if (error is not null)
            return new(FollowUpResultStatus.InvalidRequest, ErrorMessage: error);

        followUp.Title = request.Title.Trim();
        followUp.Description = NormalizeDescription(request.Description);
        followUp.DueAt = request.DueAt!.Value.ToUniversalTime();

        await repository.SaveChangesAsync(cancellationToken);
        return new(FollowUpResultStatus.Success, followUp);
    }

    public async Task<FollowUpResult<CustomerFollowUp>> UpdateStatusAsync(
        int customerId, int followUpId, UpdateFollowUpStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.IsCompleted is not bool isCompleted)
            return new(FollowUpResultStatus.InvalidRequest,
                ErrorMessage: "وضعیت انجام پیگیری الزامی هست.");

        var followUp = await repository.GetForWriteAsync(customerId, followUpId, cancellationToken);
        if (followUp is null)
            return new(FollowUpResultStatus.NotFound, ErrorMessage: "پیگیری پیدا نشد.");

        followUp.IsCompleted = isCompleted;
        await repository.SaveChangesAsync(cancellationToken);
        return new(FollowUpResultStatus.Success, followUp);
    }

    public async Task<bool> DeleteAsync(int customerId, int followUpId,
        CancellationToken cancellationToken = default)
    {
        var followUp = await repository.GetForWriteAsync(customerId, followUpId, cancellationToken);
        if (followUp is null)
            return false;

        repository.Remove(followUp);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<FollowUpResult<FollowUpPageResponse>> SearchAsync(
        string? status, string? search, int page, int pageSize,
        DateTimeOffset? dueFrom, DateTimeOffset? dueBefore,
        CancellationToken cancellationToken = default)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
            return new(FollowUpResultStatus.InvalidRequest,
                ErrorMessage: "شماره صفحه حداقل ۱ و تعداد هر صفحه بین ۱ تا ۱۰۰ باشد.");

        var skip = ((long)page - 1) * pageSize;
        if (skip > int.MaxValue)
            return new(FollowUpResultStatus.InvalidRequest,
                ErrorMessage: "شماره صفحه بیش از حد بزرگ است.");

        if (dueFrom.HasValue && dueBefore.HasValue && dueFrom.Value >= dueBefore.Value)
            return new(FollowUpResultStatus.InvalidRequest,
                ErrorMessage: "بازه موعد انجام معتبر نیست.");

        var filter = ParseFilter(status);
        if (filter is null)
            return new(FollowUpResultStatus.InvalidRequest, ErrorMessage: "فیلتر وضعیت معتبر نیست.");

        var (items, totalCount) = await repository.SearchAsync(
            filter.Value, string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            dueFrom?.ToUniversalTime(), dueBefore?.ToUniversalTime(), DateTimeOffset.UtcNow,
            (int)skip, pageSize, cancellationToken);

        return new(FollowUpResultStatus.Success, new FollowUpPageResponse
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
        });
    }

    private static FollowUpFilter? ParseFilter(string? status) =>
        status?.Trim().ToLowerInvariant() switch
        {
            null or "" or "all" => FollowUpFilter.All,
            "pending" => FollowUpFilter.Pending,
            "completed" => FollowUpFilter.Completed,
            "overdue" => FollowUpFilter.Overdue,
            _ => null
        };

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static string? Validate(string? title, string? description,
        DateTimeOffset? dueAt, bool isUpdate)
    {
        if (string.IsNullOrWhiteSpace(title))
            return isUpdate ? "عنوان پیگیری الزامی هست." : "عنوان پیگیری الزامی است.";
        if (title.Length > 200)
            return "عنوان حداکثر ۲۰۰ کاراکتر باشد.";
        if (description?.Length > 2000)
            return "توضیحات حداکثر ۲۰۰۰ کاراکتر باشد.";
        if (!dueAt.HasValue)
            return isUpdate ? "موعد انجام الزامی هست." : "موعد انجام الزامی است.";
        return null;
    }
}
#endregion
