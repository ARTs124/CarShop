using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Brands;

public class IndexModel : PageModel
{
    private readonly IBrandService _brands;
    public IndexModel(IBrandService brands) => _brands = brands;

    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    public List<BrandRow> Brands { get; private set; } = new();

    public async Task OnGetAsync() => Brands = await _brands.GetAllWithCountsAsync(Search);
}
