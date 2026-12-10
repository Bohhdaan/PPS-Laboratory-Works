using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RentalMvc.Models;

public class Rental : IValidatableObject
{
    [Display(Name = "№")]
    public int RentalId { get; set; }

    [Display(Name = "Дата видачі")]
    [Required(ErrorMessage = "Вкажіть дату видачі")]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}")]
    public DateOnly IssueDate { get; set; }

    [Display(Name = "Дата повернення")]
    [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy}", NullDisplayText = "не повернено")]
    public DateOnly? ReturnDate { get; set; }

    [Display(Name = "Клієнт")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть клієнта")]
    public int ClientId { get; set; }

    [ValidateNever]
    public Client Client { get; set; } = null!;

    [Display(Name = "Товар")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть товар")]
    public int ProductId { get; set; }

    [ValidateNever]
    public Product Product { get; set; } = null!;

    // Кількість діб і сума не зберігаються в БД, а обчислюються
    [Display(Name = "Діб")]
    public int? Days => ReturnDate is null ? null : Math.Max(1, ReturnDate.Value.DayNumber - IssueDate.DayNumber);

    [Display(Name = "Сума, грн")]
    [DisplayFormat(DataFormatString = "{0:0.00}", NullDisplayText = "—")]
    public decimal? Cost => Days * Product?.DailyRate;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReturnDate < IssueDate)
        {
            yield return new ValidationResult("Дата повернення не може бути раніше дати видачі", new[] { nameof(ReturnDate) });
        }
    }
}
