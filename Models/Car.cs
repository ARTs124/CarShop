using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarShop.Models;

// Основна сутність «Автомобіль» (сторона «багато»)
public class Car
{
    public int Id { get; set; }

    [Display(Name = "Модель")]
    [Required(ErrorMessage = "Вкажіть модель автомобіля.")]
    [StringLength(60, ErrorMessage = "Модель – не більше {1} символів.")]
    public string Model { get; set; } = "";

    [Display(Name = "Рік випуску")]
    [Required(ErrorMessage = "Вкажіть рік випуску.")]
    [Range(1990, 2100, ErrorMessage = "Рік випуску має бути від {1} до {2}.")]
    [NotAfterNextYear]
    public int Year { get; set; } = DateTime.Today.Year;

    [Display(Name = "Ціна, грн")]
    [Required(ErrorMessage = "Вкажіть ціну.")]
    [Range(typeof(decimal), "1", "100000000", ErrorMessage = "Ціна має бути більшою за 0 і не перевищувати 100 000 000 грн.")]
    [Column(TypeName = "decimal(12,2)")]
    public decimal Price { get; set; }

    [Display(Name = "Колір")]
    [Required(ErrorMessage = "Вкажіть колір.")]
    [StringLength(30, ErrorMessage = "Колір – не більше {1} символів.")]
    public string Color { get; set; } = "";

    [Display(Name = "VIN-код")]
    [Required(ErrorMessage = "Вкажіть VIN-код.")]
    [RegularExpression("^[A-HJ-NPR-Z0-9]{17}$",
        ErrorMessage = "VIN-код – 17 символів: великі латинські літери (крім I, O, Q) і цифри.")]
    public string Vin { get; set; } = "";

    [Display(Name = "Пробіг, км")]
    [Range(0, 2_000_000, ErrorMessage = "Пробіг має бути від {1} до {2} км.")]
    public int Mileage { get; set; }

    [Display(Name = "Пальне")]
    [Required(ErrorMessage = "Оберіть тип пального.")]
    [StringLength(20)]
    public string FuelType { get; set; } = "Бензин";

    [Display(Name = "Опис")]
    [StringLength(500, ErrorMessage = "Опис – не більше {1} символів.")]
    public string? Description { get; set; }

    [Display(Name = "В наявності")]
    public bool IsAvailable { get; set; } = true;

    // Зовнішній ключ і навігаційна властивість
    [Display(Name = "Марка")]
    [Required(ErrorMessage = "Оберіть марку.")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть марку.")]
    public int BrandId { get; set; }

    [Display(Name = "Марка")]
    public Brand? Brand { get; set; }

    // Маркер паралельності (rowversion) – оптимістичне блокування, день 7
    [Timestamp]
    public byte[]? RowVersion { get; set; }

    // Правило варіанта: рік випуску ≥ поточний рік − 1 – значок «Новинка» (не зберігається в БД)
    [NotMapped]
    public bool IsNew => Year >= DateTime.Today.Year - 1;

    [NotMapped]
    public string Title => $"{Brand?.Name} {Model} ({Year})".Trim();

    // Перелік допустимих типів пального
    public static readonly string[] FuelTypes = { "Бензин", "Дизель", "Гібрид", "Електро", "Газ/бензин" };
}
