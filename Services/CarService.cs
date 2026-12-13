using CarShop.Data;
using CarShop.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CarShop.Services;

public class CarService : ICarService
{
    private readonly AppDbContext _db;
    private readonly ShopOptions _options;
    private readonly ILogger<CarService> _logger;

    public CarService(AppDbContext db, IOptions<ShopOptions> options, ILogger<CarService> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    // Пошук + фільтри + сортування формують один IQueryable; SQL виконується лише в CreateAsync
    private IQueryable<Car> BuildQuery(CarQuery q)
    {
        IQueryable<Car> cars = _db.Cars
            .AsNoTracking()                       // лише читання – без відстеження змін
            .Include(c => c.Brand);               // жадібне завантаження марки (JOIN)

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();    // пошук без урахування регістру
            cars = cars.Where(c => c.Model.ToLower().Contains(s) || c.Brand!.Name.ToLower().Contains(s)
                                   || c.Color.ToLower().Contains(s));
        }
        if (q.BrandId is > 0)
            cars = cars.Where(c => c.BrandId == q.BrandId);
        if (!string.IsNullOrWhiteSpace(q.FuelType))
            cars = cars.Where(c => c.FuelType == q.FuelType);
        if (q.MaxPrice is > 0)
            cars = cars.Where(c => c.Price <= q.MaxPrice);

        return q.Sort switch
        {
            "model_desc" => cars.OrderByDescending(c => c.Model),
            "brand" => cars.OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model),
            "brand_desc" => cars.OrderByDescending(c => c.Brand!.Name).ThenBy(c => c.Model),
            "year" => cars.OrderBy(c => c.Year).ThenBy(c => c.Model),
            "year_desc" => cars.OrderByDescending(c => c.Year).ThenBy(c => c.Model),
            "price" => cars.OrderBy(c => c.Price).ThenBy(c => c.Model),
            "price_desc" => cars.OrderByDescending(c => c.Price).ThenBy(c => c.Model),
            "mileage" => cars.OrderBy(c => c.Mileage).ThenBy(c => c.Model),
            "mileage_desc" => cars.OrderByDescending(c => c.Mileage).ThenBy(c => c.Model),
            _ => cars.OrderBy(c => c.Model)
        };
    }

    public Task<PaginatedList<Car>> GetPageAsync(CarQuery query) =>
        PaginatedList<Car>.CreateAsync(BuildQuery(query), query.PageIndex, _options.PageSize);

    public Task<List<Car>> GetFilteredAsync(CarQuery query) => BuildQuery(query).ToListAsync();

    public Task<List<Car>> GetLookupAsync() =>
        _db.Cars.AsNoTracking().Include(c => c.Brand)
            .OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model).ThenBy(c => c.Year).ToListAsync();

    public Task<Car?> GetByIdAsync(int id, bool withBrand = true)
    {
        IQueryable<Car> q = _db.Cars.AsNoTracking();
        if (withBrand) q = q.Include(c => c.Brand);
        return q.FirstOrDefaultAsync(c => c.Id == id);
    }

    public Task<List<Car>> GetByYearAsync(int year) =>
        _db.Cars.AsNoTracking().Include(c => c.Brand)
            .Where(c => c.Year == year).OrderBy(c => c.Brand!.Name).ThenBy(c => c.Model).ToListAsync();

    public Task<List<Car>> GetNewestAsync(int count)
    {
        int minYear = DateTime.Today.Year - 1;               // правило «Новинка»
        return _db.Cars.AsNoTracking().Include(c => c.Brand)
            .Where(c => c.Year >= minYear && c.IsAvailable)
            .OrderByDescending(c => c.Year).ThenBy(c => c.Price)
            .Take(count).ToListAsync();
    }

    public async Task<ShopStats> GetStatsAsync()
    {
        int minYear = DateTime.Today.Year - 1;
        int cars = await _db.Cars.CountAsync();
        int brands = await _db.Brands.CountAsync();
        decimal avg = cars == 0 ? 0 : await _db.Cars.AverageAsync(c => c.Price);
        int news = await _db.Cars.CountAsync(c => c.Year >= minYear);
        return new ShopStats(cars, brands, avg, news);
    }

    public Task<bool> VinExistsAsync(string vin, int exceptId = 0)
    {
        var v = vin.Trim().ToUpper();
        return _db.Cars.AnyAsync(c => c.Id != exceptId && c.Vin == v);
    }

    public async Task<SaveResult> CreateAsync(Car car)
    {
        car.Model = car.Model.Trim();
        car.Vin = car.Vin.Trim().ToUpper();
        _db.Cars.Add(car);
        try
        {
            await _db.SaveChangesAsync();                              // INSERT
        }
        catch (DbUpdateException ex)                                   // спрацював унікальний індекс Vin
        {
            _logger.LogWarning(ex, "Не вдалося додати автомобіль {Vin}: дублікат VIN", car.Vin);
            _db.Entry(car).State = EntityState.Detached;
            return SaveResult.Duplicate;
        }
        _logger.LogInformation("Додано автомобіль {Id} «{Model}», VIN {Vin}", car.Id, car.Model, car.Vin);
        return SaveResult.Ok;
    }

    public async Task<SaveResult> UpdateAsync(Car car, byte[]? originalRowVersion)
    {
        var entity = await _db.Cars.FindAsync(car.Id);
        if (entity == null) return SaveResult.NotFound;

        // Оригінальне значення RowVersion з форми: EF Core додасть його в умову WHERE
        _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;

        // Копіюємо лише дозволені поля (захист від overposting)
        entity.Model = car.Model.Trim();
        entity.Year = car.Year;
        entity.Price = car.Price;
        entity.Color = car.Color;
        entity.Vin = car.Vin.Trim().ToUpper();
        entity.Mileage = car.Mileage;
        entity.FuelType = car.FuelType;
        entity.Description = car.Description;
        entity.IsAvailable = car.IsAvailable;
        entity.BrandId = car.BrandId;
        try
        {
            await _db.SaveChangesAsync();                              // UPDATE ... WHERE Id AND RowVersion
            _logger.LogInformation("Оновлено автомобіль {Id} «{Model}»", entity.Id, entity.Model);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час редагування автомобіля {Id}", car.Id);
            return await _db.Cars.AnyAsync(c => c.Id == car.Id) ? SaveResult.Concurrency : SaveResult.NotFound;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Не вдалося оновити автомобіль {Id}: дублікат VIN", car.Id);
            return SaveResult.Duplicate;
        }
    }

    public async Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion)
    {
        var entity = await _db.Cars.FindAsync(id);
        if (entity == null) return SaveResult.NotFound;
        if (originalRowVersion != null)
            _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;
        _db.Cars.Remove(entity);
        try
        {
            await _db.SaveChangesAsync();                              // DELETE
            _logger.LogInformation("Видалено автомобіль {Id} «{Model}»", id, entity.Model);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час видалення автомобіля {Id}", id);
            return SaveResult.Concurrency;
        }
    }

    // Обробник варіанта: знизити ціну на percent % (результат округлюється до гривні)
    public async Task<decimal?> ApplyDiscountAsync(int id, int percent)
    {
        var entity = await _db.Cars.FindAsync(id);
        if (entity == null) return null;
        var newPrice = Math.Round(entity.Price * (100 - percent) / 100m, 0, MidpointRounding.AwayFromZero);
        if (newPrice <= 0) newPrice = 1;                               // ціна завжди > 0
        _logger.LogInformation("Знижка {Percent}% на автомобіль {Id}: {Old} -> {New}", percent, id, entity.Price, newPrice);
        entity.Price = newPrice;
        await _db.SaveChangesAsync();
        return newPrice;
    }
}
