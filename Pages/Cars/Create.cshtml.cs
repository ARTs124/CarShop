using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarShop.Pages.Cars;

public class CreateModel : PageModel
{
    private const string DuplicateVin = "Автомобіль з таким VIN-кодом уже є в каталозі.";
    private readonly ICarService _cars;
    private readonly IBrandService _brands;

    public CreateModel(ICarService cars, IBrandService brands)
    {
        _cars = cars;
        _brands = brands;
    }

    [BindProperty]
    public Car Car { get; set; } = new();

    public async Task OnGetAsync() => await LoadBrandsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        // Додаткова перевірка унікальності VIN (повідомлення в asp-validation-summary)
        if (ModelState.IsValid && await _cars.VinExistsAsync(Car.Vin))
            ModelState.AddModelError(string.Empty, DuplicateVin);

        if (!ModelState.IsValid)
        {
            await LoadBrandsAsync();
            return Page();                                         // повторний показ форми з помилками
        }

        // Створюємо новий об'єкт лише з полів форми (Id і RowVersion з форми не беруться)
        var car = new Car
        {
            BrandId = Car.BrandId, Model = Car.Model, Year = Car.Year, Price = Car.Price,
            Color = Car.Color, Vin = Car.Vin, Mileage = Car.Mileage, FuelType = Car.FuelType,
            Description = Car.Description, IsAvailable = Car.IsAvailable
        };
        if (await _cars.CreateAsync(car) == SaveResult.Duplicate)
        {
            ModelState.AddModelError(string.Empty, DuplicateVin);
            await LoadBrandsAsync();
            return Page();
        }
        TempData["Message"] = $"Автомобіль «{car.Model}» ({car.Year}) додано.";
        return RedirectToPage("Index");                            // Post-Redirect-Get
    }

    private async Task LoadBrandsAsync() =>
        ViewData["Brands"] = new SelectList(await _brands.GetLookupAsync(), "Id", "Name");
}
