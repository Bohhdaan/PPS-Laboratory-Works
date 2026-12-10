using System.ComponentModel.DataAnnotations;

namespace RentalMaui.Services;

// Перевіряє атрибути валідації моделі (Required, Range, RegularExpression, IValidatableObject)
public static class ModelValidator
{
    public static List<string> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results.Select(r => r.ErrorMessage ?? "").ToList();
    }
}
