using System.ComponentModel.DataAnnotations;

namespace HelpDeskMini.Web.Validation.RequestValidations;

public class MinimumWordsAttribute : ValidationAttribute
{
    private readonly int _minWords;

    public MinimumWordsAttribute(int minWords)
    {
        _minWords = minWords;
    }

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is null)
        {
            return ValidationResult.Success;
        }

        if (value is string text)
        {
            var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= _minWords)
            {
                return ValidationResult.Success;
            }
        }

        return new ValidationResult(
            $"Полето {validationContext.DisplayName} трябва да съдържа поне {_minWords} думи.");
    }
}
