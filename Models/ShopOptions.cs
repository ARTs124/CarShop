using System.ComponentModel.DataAnnotations;

namespace CarShop.Models;

// Параметри автосалону із секції "Shop" файлу appsettings.json (шаблон Options, день 9)
public class ShopOptions
{
    public const string SectionName = "Shop";

    [Required]
    public string SiteName { get; set; } = "CarShop";

    [Range(2, 50)]
    public int PageSize { get; set; } = 6;

    [Range(1, 50)]
    public int DiscountPercent { get; set; } = 5;   // знижка обробника OnPostDiscount
}
