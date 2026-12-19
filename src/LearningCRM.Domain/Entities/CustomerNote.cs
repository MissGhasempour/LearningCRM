namespace LearningCRM.Domain.Entities;

public class CustomerNote
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}