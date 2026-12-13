using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class InfoModel : PageModel
{
    private readonly IBrandService _brands;
    public InfoModel(IBrandService brands) => _brands = brands;

    public string? Name { get; private set; }
    public Brand? Brand { get; private set; }

    public async Task OnGetAsync(string? brand)
    {
        Name = brand;
        if (!string.IsNullOrWhiteSpace(brand))
            Brand = await _brands.FindByNameAsync(brand);
    }
}
