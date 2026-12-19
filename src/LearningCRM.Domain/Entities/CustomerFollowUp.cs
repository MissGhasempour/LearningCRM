namespace LearningCRM.Domain.Entities;

public class CustomerFollowUp
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTimeOffset DueAt { get; set; }

    public bool IsCompleted { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}