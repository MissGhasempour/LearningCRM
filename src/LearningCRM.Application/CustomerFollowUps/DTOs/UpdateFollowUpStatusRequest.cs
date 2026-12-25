using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.CustomerFollowUps.DTOs;

public class UpdateFollowUpStatusRequest
{
    [Required(ErrorMessage = "وضعیت انجام پیگیری الزامی است.")]
    public bool? IsCompleted { get; set; }
}
