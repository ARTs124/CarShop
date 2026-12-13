using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class EditModel : PageModel
{
    private readonly IBrandService _brands;
    public EditModel(IBrandService brands) => _brands = brands;

    [BindProperty]
    public Brand Brand { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var brand = await _brands.GetByIdAsync(id);
        if (brand == null) return NotFound();
        Brand = brand;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Brand.Id = id;
        if (ModelState.IsValid && await _brands.NameExistsAsync(Brand.Name, exceptId: id))
            ModelState.AddModelError("Brand.Name", "Марка з такою назвою вже існує.");
        if (!ModelState.IsValid) return Page();

        if (await _brands.UpdateAsync(Brand) == SaveResult.NotFound) return NotFound();
        TempData["Message"] = $"Дані марки «{Brand.Name}» оновлено.";
        return RedirectToPage("Index");
    }
}
