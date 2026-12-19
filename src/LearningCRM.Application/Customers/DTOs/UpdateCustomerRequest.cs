using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Api.Contracts;

public class UpdateCustomerRequest : CreateCustomerRequest
{
    [Required(ErrorMessage = "وضعیت مشتری الزامی است.")]
    public bool? IsActive { get; set; }
}