using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class DeleteModel : PageModel
{
    private readonly IBrandService _brands;
    public DeleteModel(IBrandService brands) => _brands = brands;

    public Brand Brand { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var brand = await _brands.GetByIdAsync(id, withCars: true);
        if (brand == null) return NotFound();
        Brand = brand;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        switch (await _brands.DeleteAsync(id))
        {
            case DeleteBrandResult.Ok:
                TempData["Message"] = "Марку видалено.";
                return RedirectToPage("Index");
            case DeleteBrandResult.HasCars:
                TempData["Error"] = "Неможливо видалити марку, яка має автомобілі в каталозі.";
                return RedirectToPage(new { id });
            default:
                return NotFound();
        }
    }
}
