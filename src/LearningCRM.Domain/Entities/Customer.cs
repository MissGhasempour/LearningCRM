namespace LearningCRM.Domain.Entities;
    public class Customer
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

    }
