namespace LearningCRM.Application.CustomerFollowUps.DTOs
{
    public class FollowUpListItemResponse
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTimeOffset DueAt { get; set; }

        public bool IsCompleted { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
    }
}
