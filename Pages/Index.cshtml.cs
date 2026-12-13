using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages;

public class IndexModel : PageModel
{
    private readonly ICarService _cars;
    public IndexModel(ICarService cars) => _cars = cars;

    public ShopStats Stats { get; private set; } = new(0, 0, 0, 0);
    public List<Car> Newest { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _cars.GetStatsAsync();
        Newest = await _cars.GetNewestAsync(3);
    }
}
