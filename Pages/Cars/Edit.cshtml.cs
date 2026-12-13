using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarShop.Pages.Cars;

public class EditModel : PageModel
{
    private const string DuplicateVin = "Автомобіль з таким VIN-кодом уже є в каталозі.";
    private readonly ICarService _cars;
    private readonly IBrandService _brands;

    public EditModel(ICarService cars, IBrandService brands)
    {
        _cars = cars;
        _brands = brands;
    }

    [BindProperty]
    public Car Car { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var car = await _cars.GetByIdAsync(id, withBrand: false);
        if (car == null) return NotFound();
        Car = car;
        await LoadBrandsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Car.Id = id;                                               // Id береться з маршруту, а не з форми
        if (ModelState.IsValid && await _cars.VinExistsAsync(Car.Vin, exceptId: id))
            ModelState.AddModelError(string.Empty, DuplicateVin);

        if (!ModelState.IsValid)
        {
            await LoadBrandsAsync();
            return Page();
        }

        switch (await _cars.UpdateAsync(Car, Car.RowVersion))
        {
            case SaveResult.NotFound:
                return NotFound();
            case SaveResult.Duplicate:
                ModelState.AddModelError(string.Empty, DuplicateVin);
                await LoadBrandsAsync();
                return Page();
            case SaveResult.Concurrency:
                // Показуємо актуальні дані з бази та нове значення RowVersion
                var current = await _cars.GetByIdAsync(id, withBrand: false);
                ModelState.Clear();
                if (current != null) Car = current;
                ModelState.AddModelError(string.Empty,
                    "Запис змінив інший користувач. Нижче показано актуальні дані – внесіть зміни повторно та збережіть.");
                await LoadBrandsAsync();
                return Page();
        }
        TempData["Message"] = $"Автомобіль «{Car.Model}» ({Car.Year}) оновлено.";
        return RedirectToPage("Index");
    }

    private async Task LoadBrandsAsync() =>
        ViewData["Brands"] = new SelectList(await _brands.GetLookupAsync(), "Id", "Name");
}
