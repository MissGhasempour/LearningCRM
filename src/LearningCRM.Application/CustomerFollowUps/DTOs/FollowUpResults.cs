#region Follow Up Results
namespace LearningCRM.Application.CustomerFollowUps.DTOs;

public enum FollowUpFilter
{
    All,
    Pending,
    Completed,
    Overdue
}

public enum FollowUpResultStatus
{
    Success,
    NotFound,
    InvalidRequest
}

public sealed record FollowUpResult<T>(
    FollowUpResultStatus Status,
    T? Data = null,
    string? ErrorMessage = null) where T : class;
#endregion
