namespace CarShop.Models;

// Параметри пошуку, фільтрації, сортування і пагінації списку автомобілів (день 8)
public class CarQuery
{
    public string? Search { get; set; }
    public int? BrandId { get; set; }
    public string? FuelType { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }
    public int PageIndex { get; set; } = 1;

    // Параметри для тег-хелпера asp-all-route-data: зберігають стан під час переходів
    public Dictionary<string, string> ToRouteData(string? sort = null, int? page = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Search)) d["search"] = Search;
        if (BrandId is > 0) d["brandId"] = BrandId.Value.ToString();
        if (!string.IsNullOrWhiteSpace(FuelType)) d["fuelType"] = FuelType;
        if (MaxPrice is > 0) d["maxPrice"] = MaxPrice.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var s = sort ?? Sort;
        if (!string.IsNullOrWhiteSpace(s)) d["sort"] = s;
        if (page is > 1) d["pageIndex"] = page.Value.ToString();
        return d;
    }
}
