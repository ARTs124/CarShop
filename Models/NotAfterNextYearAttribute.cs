using System.ComponentModel.DataAnnotations;

namespace CarShop.Models;

// Власний атрибут: рік випуску не може бути пізнішим за наступний рік
// (модельний рік наступного року дозволений, як у реальних автосалонах)
[AttributeUsage(AttributeTargets.Property)]
public class NotAfterNextYearAttribute : ValidationAttribute
{
    public NotAfterNextYearAttribute()
        : base("Поле «{0}» не може бути пізнішим за {1} рік.") { }

    public override string FormatErrorMessage(string name) =>
        string.Format(ErrorMessageString, name, DateTime.Today.Year + 1);

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is int year && year > DateTime.Today.Year + 1)
            return new ValidationResult(FormatErrorMessage(context.DisplayName),
                new[] { context.MemberName! });
        return ValidationResult.Success;
    }
}
