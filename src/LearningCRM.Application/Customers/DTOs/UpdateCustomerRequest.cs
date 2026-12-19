using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.Customers.DTOs;

public class UpdateCustomerRequest : CreateCustomerRequest
{
    [Required(ErrorMessage = "وضعیت مشتری الزامی است.")]
    public bool? IsActive { get; set; }
}