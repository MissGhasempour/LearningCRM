using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.Customers.DTOs
{
public class CreateCustomerRequest
{
    [Required(ErrorMessage = "نام مشتری الزامی است.")]
    [StringLength(
        100,
        ErrorMessage = "نام حداکثر ۱۰۰ کاراکتر باشد."
    )]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس الزامی است.")]
    [StringLength(
        20,
        ErrorMessage = "شماره تماس حداکثر ۲۰ کاراکتر باشد."
    )]
    [Phone(ErrorMessage = "شماره تماس معتبر نیست.")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
    public string? Email { get; set; }
}
}