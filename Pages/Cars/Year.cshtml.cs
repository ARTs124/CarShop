using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarShop.Pages.Cars;

public class YearModel : PageModel
{
    private readonly ICarService _cars;
    public YearModel(ICarService cars) => _cars = cars;

    public int Year { get; private set; }
    public List<Car> Cars { get; private set; } = new();

    public async Task OnGetAsync(int year)
    {
        Year = year;
        Cars = await _cars.GetByYearAsync(year);
    }
}
