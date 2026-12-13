using System.Text;
using CarShop.Models;
using CarShop.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CarShop.Pages.Cars;

public class IndexModel : PageModel
{
    private readonly ICarService _cars;
    private readonly IBrandService _brands;

    public IndexModel(ICarService cars, IBrandService brands)
    {
        _cars = cars;
        _brands = brands;
    }

    // Параметри рядка запиту: ?search=...&brandId=...&fuelType=...&maxPrice=...&sort=...&pageIndex=...
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? BrandId { get; set; }
    [BindProperty(SupportsGet = true)] public string? FuelType { get; set; }
    [BindProperty(SupportsGet = true)] public decimal? MaxPrice { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    public PaginatedList<Car> Cars { get; private set; } = new(new(), 0, 1, 1);
    public SelectList BrandOptions { get; private set; } = default!;

    public CarQuery Query => new()
    {
        Search = Search, BrandId = BrandId, FuelType = FuelType, MaxPrice = MaxPrice,
        Sort = Sort, PageIndex = PageIndex
    };

    // Наступний напрям сортування для заголовка стовпця
    public string SortFor(string column) => Sort == column ? column + "_desc" : column;
    public string SortIcon(string column) => Sort == column ? " ▲" : Sort == column + "_desc" ? " ▼" : "";

    public Dictionary<string, string> Route(string? sort = null, int? page = null)
    {
        var d = Query.ToRouteData(sort, page);
        if (View == "cards") d["view"] = "cards";
        return d;
    }

    public async Task OnGetAsync()
    {
        Cars = await _cars.GetPageAsync(Query);
        BrandOptions = new SelectList(await _brands.GetLookupAsync(), "Id", "Name", BrandId);
    }

    // Експорт поточної вибірки (з урахуванням пошуку і фільтрів) у CSV: /Cars?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _cars.GetFilteredAsync(Query);
        var sb = new StringBuilder();
        sb.AppendLine("Id;Марка;Модель;Рік;Ціна, грн;Колір;VIN;Пробіг, км;Пальне;В наявності");
        foreach (var c in list)
            sb.AppendLine(string.Join(";", c.Id, Csv(c.Brand?.Name), Csv(c.Model), c.Year,
                c.Price.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                Csv(c.Color), c.Vin, c.Mileage, Csv(c.FuelType), c.IsAvailable ? "так" : "ні"));
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "cars.csv");               // UTF-8 з BOM, розділювач «;»
    }

    // Екранування поля CSV: лапки навколо значень з «;», лапками або переведенням рядка
    private static string Csv(string? value)
    {
        value ??= "";
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value; // захист від CSV-ін'єкцій
        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
