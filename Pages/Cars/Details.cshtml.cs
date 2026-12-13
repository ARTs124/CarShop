using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace CarShop.Pages.Cars;

public class DetailsModel : PageModel
{
    private readonly ICarService _cars;
    private readonly ShopOptions _options;

    public DetailsModel(ICarService cars, IOptions<ShopOptions> options)
    {
        _cars = cars;
        _options = options.Value;
    }

    public Car Car { get; private set; } = default!;
    public int DiscountPercent => _options.DiscountPercent;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var car = await _cars.GetByIdAsync(id);
        if (car == null) return NotFound();                        // /Cars/Details/999 -> 404
        Car = car;
        return Page();
    }

    // Іменований обробник варіанта (лише Admin): POST /Cars/Details/5?handler=Discount
    public async Task<IActionResult> OnPostDiscountAsync(int id)
    {
        if (!User.IsInRole("Admin")) return Forbid();
        var newPrice = await _cars.ApplyDiscountAsync(id, _options.DiscountPercent);
        if (newPrice == null) return NotFound();
        TempData["Message"] = $"Ціну знижено на {_options.DiscountPercent} %. Нова ціна: {newPrice.Value.Uah()}.";
        return RedirectToPage(new { id });                         // Post-Redirect-Get
    }
}
