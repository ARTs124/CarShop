using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarShop.Pages.Compare;

// Додаткова функція варіанта 2: порівняння двох автомобілів (GET /Compare?car1=1&car2=5)
public class IndexModel : PageModel
{
    private readonly ICarService _cars;
    public IndexModel(ICarService cars) => _cars = cars;

    [BindProperty(SupportsGet = true)] public int? Car1 { get; set; }
    [BindProperty(SupportsGet = true)] public int? Car2 { get; set; }

    public SelectList CarOptions { get; private set; } = default!;
    public SelectList CarOptions2 { get; private set; } = default!;
    public Car? Left { get; private set; }
    public Car? Right { get; private set; }
    public string? ErrorMessage { get; private set; }
    public List<CompareRow> Rows { get; } = new();

    // Рядок таблиці порівняння; Winner: 0 – рівні/не порівнюється, 1 – лівий кращий, 2 – правий кращий
    public record CompareRow(string Name, string Left, string Right, int Winner);

    public async Task<IActionResult> OnGetAsync()
    {
        var all = await _cars.GetLookupAsync();
        var items = all.Select(c => new { c.Id, Text = $"{c.Brand?.Name} {c.Model} ({c.Year}), {c.Price.Uah()}" }).ToList();
        CarOptions = new SelectList(items, "Id", "Text", Car1);
        CarOptions2 = new SelectList(items, "Id", "Text", Car2);

        if (Car1 == null && Car2 == null) return Page();          // форма ще не надсилалася
        if (Car1 == null || Car2 == null)
        {
            ErrorMessage = "Оберіть два автомобілі для порівняння.";
            return Page();
        }
        if (Car1 == Car2)
        {
            ErrorMessage = "Не можна порівняти автомобіль сам із собою. Оберіть інший автомобіль.";
            return Page();
        }

        Left = all.FirstOrDefault(c => c.Id == Car1);
        Right = all.FirstOrDefault(c => c.Id == Car2);
        if (Left == null || Right == null)
        {
            ErrorMessage = "Автомобіль не знайдено – можливо, його вже продано й видалено з каталогу.";
            Left = Right = null;
            return Page();
        }
        BuildRows(Left, Right);
        return Page();
    }

    private void BuildRows(Car l, Car r)
    {
        static int Less<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) < 0 ? 1 : a.CompareTo(b) > 0 ? 2 : 0;
        static int More<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) > 0 ? 1 : a.CompareTo(b) < 0 ? 2 : 0;
        static string Km(int v) => v.ToString("#,0").Replace(",", " ") + " км";

        Rows.Add(new("Марка", l.Brand?.Name ?? "", r.Brand?.Name ?? "", 0));
        Rows.Add(new("Модель", l.Model, r.Model, 0));
        Rows.Add(new("Ціна", l.Price.Uah(), r.Price.Uah(), Less(l.Price, r.Price)));       // дешевше – краще
        Rows.Add(new("Рік випуску", l.Year.ToString(), r.Year.ToString(), More(l.Year, r.Year))); // новіший – краще
        Rows.Add(new("Пробіг", Km(l.Mileage), Km(r.Mileage), Less(l.Mileage, r.Mileage)));  // менший – краще
        Rows.Add(new("Пальне", l.FuelType, r.FuelType, 0));
        Rows.Add(new("Колір", l.Color, r.Color, 0));
        Rows.Add(new("Новинка", l.IsNew ? "так" : "ні", r.IsNew ? "так" : "ні", 0));
        Rows.Add(new("В наявності", l.IsAvailable ? "так" : "ні", r.IsAvailable ? "так" : "ні", 0));
    }
}
