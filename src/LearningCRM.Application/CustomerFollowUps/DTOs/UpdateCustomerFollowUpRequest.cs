using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.CustomerFollowUps.DTOs;

public class UpdateCustomerFollowUpRequest
{
    [Required(ErrorMessage = "عنوان پیگیری الزامی است.")]
    [StringLength(200, ErrorMessage = "عنوان حداکثر ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "توضیحات حداکثر ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "موعد انجام الزامی است.")]
    public DateTimeOffset? DueAt { get; set; }
}
