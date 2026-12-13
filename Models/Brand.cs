using System.ComponentModel.DataAnnotations;

namespace CarShop.Models;

// Пов'язана (довідкова) сутність «Марка» – сторона «один»
public class Brand : IValidatableObject
{
    public int Id { get; set; }

    [Display(Name = "Назва марки")]
    [Required(ErrorMessage = "Вкажіть назву марки.")]
    [StringLength(60, ErrorMessage = "Назва марки – не більше {1} символів.")]
    public string Name { get; set; } = "";

    [Display(Name = "Країна")]
    [StringLength(60, ErrorMessage = "Назва країни – не більше {1} символів.")]
    public string? Country { get; set; }

    [Display(Name = "Вебсайт")]
    [Url(ErrorMessage = "Вкажіть адресу у форматі https://site.com.")]
    [StringLength(200)]
    public string? Website { get; set; }

    [Display(Name = "Рік заснування")]
    [Range(1850, 2100, ErrorMessage = "Рік заснування має бути від {1} до {2}.")]
    public int? FoundedYear { get; set; }

    // Навігаційна властивість: «багато» автомобілів однієї марки
    public List<Car> Cars { get; set; } = new();

    // Перевірка, що залежить від поточної дати (IValidatableObject)
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (FoundedYear > DateTime.Today.Year)
            yield return new ValidationResult("Рік заснування не може бути більшим за поточний.",
                new[] { nameof(FoundedYear) });
    }
}
