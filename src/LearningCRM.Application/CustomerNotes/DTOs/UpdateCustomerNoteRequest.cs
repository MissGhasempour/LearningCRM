using System.ComponentModel.DataAnnotations;

namespace LearningCRM.Application.CustomerNotes.DTOs;

public class UpdateCustomerNoteRequest
{
    [Required(ErrorMessage = "متن یادداشت الزامی است.")]
    [StringLength(2000, ErrorMessage = "یادداشت حداکثر ۲۰۰۰ کاراکتر باشد.")]
    public string Text { get; set; } = string.Empty;
}
