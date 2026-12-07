
using System.ComponentModel.DataAnnotations;

namespace OrvosiRendelo.Shared.Validation;

public class NotWhitespaceAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not string text)
        {
            return false;
        }

        return !string.IsNullOrWhiteSpace(text);
    }
}
