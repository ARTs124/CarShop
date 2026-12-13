using CarShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Data;

// Контекст бази даних: таблиці предметної області + таблиці ASP.NET Core Identity (день 10)
public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);          // обов'язково: конфігурація таблиць Identity

        modelBuilder.Entity<Brand>(e =>
        {
            e.HasIndex(b => b.Name).IsUnique();      // унікальна назва марки
        });

        modelBuilder.Entity<Car>(e =>
        {
            e.HasOne(c => c.Brand)
             .WithMany(b => b.Cars)
             .HasForeignKey(c => c.BrandId)
             .OnDelete(DeleteBehavior.Restrict);     // не видаляти марку, що має автомобілі
            e.HasIndex(c => c.Vin).IsUnique();       // VIN-код унікальний
            e.Property(c => c.Vin).HasMaxLength(17).IsFixedLength();
        });

        SeedData.Seed(modelBuilder);                 // початкові дані (HasData)
    }
}
