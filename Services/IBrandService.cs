using CarShop.Models;

namespace CarShop.Services;

public interface IBrandService
{
    Task<List<BrandRow>> GetAllWithCountsAsync(string? search);
    Task<List<Brand>> GetLookupAsync();
    Task<Brand?> GetByIdAsync(int id, bool withCars = false);
    Task<Brand?> FindByNameAsync(string name);
    Task<bool> NameExistsAsync(string name, int exceptId = 0);
    Task CreateAsync(Brand brand);
    Task<SaveResult> UpdateAsync(Brand brand);
    Task<DeleteBrandResult> DeleteAsync(int id);
}

// Рядок списку марок з агрегатами (проєкція Select)
public record BrandRow(int Id, string Name, string? Country, int? FoundedYear, int CarCount, decimal? MinPrice);

public enum DeleteBrandResult { Ok, NotFound, HasCars }
