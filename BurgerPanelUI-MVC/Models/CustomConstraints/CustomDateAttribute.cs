using System.ComponentModel.DataAnnotations;

namespace CA.Validation;

public class CustomDateAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        var dateMin = DateTime.Parse("01/01/1900");
        var dateMax = DateTime.Now;
        DateTime.TryParse(value?.ToString() ?? "01/01/1800", out var date);
        return date > dateMin && date <= dateMax;
    }
}