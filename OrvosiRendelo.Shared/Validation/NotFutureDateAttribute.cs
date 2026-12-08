
using System.ComponentModel.DataAnnotations;

namespace OrvosiRendelo.Shared.Validation;

public class NotFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not DateTime date)
        {
            return false;
        }

        return date.Date <= DateTime.Today;
    }
}
