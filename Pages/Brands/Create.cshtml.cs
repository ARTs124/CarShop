using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class CreateModel : PageModel
{
    private readonly IBrandService _brands;
    public CreateModel(IBrandService brands) => _brands = brands;

    [BindProperty]
    public Brand Brand { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid && await _brands.NameExistsAsync(Brand.Name))
            ModelState.AddModelError("Brand.Name", "Марка з такою назвою вже існує.");
        if (!ModelState.IsValid) return Page();

        var brand = new Brand
        {
            Name = Brand.Name, Country = Brand.Country,
            Website = Brand.Website, FoundedYear = Brand.FoundedYear
        };
        await _brands.CreateAsync(brand);
        TempData["Message"] = $"Марку «{brand.Name}» додано.";
        return RedirectToPage("Index");
    }
}
