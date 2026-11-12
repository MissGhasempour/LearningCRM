using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Api.Contracts;

public class UpdateFollowUpStatusRequest
{
    [Required(ErrorMessage = "وضعیت انجام پیگیری الزامی است.")]
    public bool? IsCompleted { get; set; }
}