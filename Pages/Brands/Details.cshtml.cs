using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class DetailsModel : PageModel
{
    private readonly IBrandService _brands;
    public DetailsModel(IBrandService brands) => _brands = brands;

    public Brand Brand { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var brand = await _brands.GetByIdAsync(id, withCars: true);   // Include(d => d.Cars)
        if (brand == null) return NotFound();
        Brand = brand;
        return Page();
    }
}
