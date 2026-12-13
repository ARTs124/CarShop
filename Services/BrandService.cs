using CarShop.Data;
using CarShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Services;

public class BrandService : IBrandService
{
    private readonly AppDbContext _db;
    private readonly ILogger<BrandService> _logger;

    public BrandService(AppDbContext db, ILogger<BrandService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public Task<List<BrandRow>> GetAllWithCountsAsync(string? search)
    {
        var q = _db.Brands.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(b => b.Name.ToLower().Contains(s) || (b.Country != null && b.Country.ToLower().Contains(s)));
        }
        // Проєкція: COUNT і MIN обчислюються сервером БД у підзапитах, автомобілі не завантажуються
        return q.OrderBy(b => b.Name)
            .Select(b => new BrandRow(b.Id, b.Name, b.Country, b.FoundedYear,
                b.Cars.Count, b.Cars.Min(c => (decimal?)c.Price)))
            .ToListAsync();
    }

    public Task<List<Brand>> GetLookupAsync() =>
        _db.Brands.AsNoTracking().OrderBy(b => b.Name).ToListAsync();

    public Task<Brand?> GetByIdAsync(int id, bool withCars = false)
    {
        IQueryable<Brand> q = _db.Brands.AsNoTracking();
        if (withCars) q = q.Include(b => b.Cars.OrderByDescending(c => c.Year)); // відфільтроване Include
        return q.FirstOrDefaultAsync(b => b.Id == id);
    }

    public Task<Brand?> FindByNameAsync(string name)
    {
        var n = name.Trim().ToLower();
        return _db.Brands.AsNoTracking().Include(b => b.Cars)
            .FirstOrDefaultAsync(b => b.Name.ToLower() == n || b.Name.ToLower().StartsWith(n));
    }

    public Task<bool> NameExistsAsync(string name, int exceptId = 0)
    {
        var n = name.Trim().ToLower();
        return _db.Brands.AnyAsync(b => b.Id != exceptId && b.Name.ToLower() == n);
    }

    public async Task CreateAsync(Brand brand)
    {
        brand.Name = brand.Name.Trim();
        _db.Brands.Add(brand);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Додано марку {Id} «{Name}»", brand.Id, brand.Name);
    }

    public async Task<SaveResult> UpdateAsync(Brand brand)
    {
        var entity = await _db.Brands.FindAsync(brand.Id);
        if (entity == null) return SaveResult.NotFound;
        entity.Name = brand.Name.Trim();
        entity.Country = brand.Country;
        entity.Website = brand.Website;
        entity.FoundedYear = brand.FoundedYear;
        await _db.SaveChangesAsync();
        _logger.LogInformation("Оновлено марку {Id} «{Name}»", entity.Id, entity.Name);
        return SaveResult.Ok;
    }

    public async Task<DeleteBrandResult> DeleteAsync(int id)
    {
        var entity = await _db.Brands.FindAsync(id);
        if (entity == null) return DeleteBrandResult.NotFound;
        if (await _db.Cars.AnyAsync(c => c.BrandId == id))
            return DeleteBrandResult.HasCars;               // DeleteBehavior.Restrict
        _db.Brands.Remove(entity);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Видалено марку {Id} «{Name}»", id, entity.Name);
        return DeleteBrandResult.Ok;
    }
}
