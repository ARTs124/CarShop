using CarShop.Models;

namespace CarShop.Services;

// Сервіс доступу до даних автомобілів: сторінки працюють через інтерфейс, а не через DbContext (день 9)
public interface ICarService
{
    Task<PaginatedList<Car>> GetPageAsync(CarQuery query);
    Task<List<Car>> GetFilteredAsync(CarQuery query);   // для експорту CSV
    Task<List<Car>> GetLookupAsync();                   // для списків вибору (порівняння)
    Task<Car?> GetByIdAsync(int id, bool withBrand = true);
    Task<List<Car>> GetByYearAsync(int year);
    Task<List<Car>> GetNewestAsync(int count);
    Task<ShopStats> GetStatsAsync();
    Task<bool> VinExistsAsync(string vin, int exceptId = 0);
    Task<SaveResult> CreateAsync(Car car);
    Task<SaveResult> UpdateAsync(Car car, byte[]? originalRowVersion);
    Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion);
    Task<decimal?> ApplyDiscountAsync(int id, int percent);
}

public record ShopStats(int CarCount, int BrandCount, decimal AveragePrice, int NewCount);

public enum SaveResult { Ok, NotFound, Concurrency, Duplicate }
