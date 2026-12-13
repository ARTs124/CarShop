using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Cars;

public class DeleteModel : PageModel
{
    private readonly ICarService _cars;
    public DeleteModel(ICarService cars) => _cars = cars;

    public Car Car { get; private set; } = default!;

    [BindProperty]
    public byte[]? RowVersion { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var car = await _cars.GetByIdAsync(id);
        if (car == null) return NotFound();
        Car = car;
        RowVersion = car.RowVersion;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var result = await _cars.DeleteAsync(id, RowVersion);
        switch (result)
        {
            case SaveResult.Ok:
                TempData["Message"] = "Запис видалено.";
                return RedirectToPage("Index");
            case SaveResult.Concurrency:
                TempData["Error"] = "Запис змінив інший користувач після відкриття сторінки. Перевірте дані й повторіть видалення.";
                return RedirectToPage(new { id });
            default:
                TempData["Error"] = "Запис не знайдено – можливо, його вже видалено.";
                return RedirectToPage("Index");
        }
    }
}
