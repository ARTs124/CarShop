using CarShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CarShop.Data;

// Початкове заповнення методом HasData: дані стають частиною міграції
public static class SeedData
{
    public static void Seed(ModelBuilder mb)
    {
        mb.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Toyota", Country = "Японія", Website = "https://www.toyota.ua", FoundedYear = 1937 },
            new Brand { Id = 2, Name = "Volkswagen", Country = "Німеччина", Website = "https://www.vw.com.ua", FoundedYear = 1937 },
            new Brand { Id = 3, Name = "Škoda", Country = "Чехія", Website = "https://www.skoda-auto.ua", FoundedYear = 1895 },
            new Brand { Id = 4, Name = "Renault", Country = "Франція", Website = "https://www.renault.ua", FoundedYear = 1899 },
            new Brand { Id = 5, Name = "Hyundai", Country = "Південна Корея", Website = "https://www.hyundai.com.ua", FoundedYear = 1967 },
            new Brand { Id = 6, Name = "Kia", Country = "Південна Корея", Website = "https://www.kia.com/ua", FoundedYear = 1944 },
            new Brand { Id = 7, Name = "BMW", Country = "Німеччина", Website = "https://www.bmw.ua", FoundedYear = 1916 },
            new Brand { Id = 8, Name = "Tesla", Country = "США", Website = "https://www.tesla.com", FoundedYear = 2003 },
            new Brand { Id = 9, Name = "Mazda", Country = "Японія", Website = "https://www.mazda.ua", FoundedYear = 1920 },
            new Brand { Id = 10, Name = "Nissan", Country = "Японія", Website = "https://www.nissan.ua", FoundedYear = 1933 });

        mb.Entity<Car>().HasData(
            C(1, 1, "Corolla", 2025, 1_185_000, "Білий", "JTDB4MEE0S3012345", 0, "Гібрид", "Новий автомобіль, гібридна силова установка 1.8 л."),
            C(2, 1, "RAV4", 2023, 1_540_000, "Сірий металік", "JTMW43FV5PD123456", 28_500, "Гібрид", "Повний привід, один власник, сервісна книжка."),
            C(3, 1, "Camry", 2021, 1_210_000, "Чорний", "4T1B11HK7MU234567", 61_000, "Бензин", "Двигун 2.5 л, шкіряний салон."),
            C(4, 2, "Golf", 2020, 715_000, "Синій", "WVWZZZCDZLW345678", 74_300, "Дизель", "Двигун 2.0 TDI, механічна коробка передач."),
            C(5, 2, "Tiguan", 2025, 1_620_000, "Білий перламутр", "WVGZZZ5NZSW456789", 0, "Бензин", "Новий кросовер, комплектація Life."),
            C(6, 2, "ID.4", 2024, 1_350_000, "Сріблястий", "WVGZZZE2ZRP567890", 9_800, "Електро", "Запас ходу до 520 км."),
            C(7, 3, "Octavia", 2022, 905_000, "Зелений", "TMBJR7NX6NY678901", 42_000, "Бензин", "Ліфтбек, двигун 1.4 TSI, DSG."),
            C(8, 3, "Kodiaq", 2026, 1_890_000, "Чорний", "TMBLJ9NS1T0789012", 0, "Дизель", "Сім місць, повний привід."),
            C(9, 4, "Duster", 2024, 765_000, "Помаранчевий", "VF1HJD20X72890123", 12_400, "Газ/бензин", "Заводське газобалонне обладнання."),
            C(10, 4, "Megane", 2019, 455_000, "Червоний", "VF1RFB00X61901234", 98_000, "Дизель", "Універсал, економна витрата."),
            C(11, 5, "Tucson", 2025, 1_420_000, "Сірий", "TMAJ381AASJ012345", 0, "Гібрид", "Новий автомобіль від офіційного дилера."),
            C(12, 5, "Elantra", 2022, 820_000, "Білий", "KMHLM41AANU123450", 38_700, "Бензин", "Седан, автоматична коробка передач."),
            C(13, 6, "Sportage", 2023, 1_260_000, "Синій металік", "U5YPK81ABPL234561", 25_600, "Бензин", "Комплектація Prestige, камера 360°."),
            C(14, 6, "Ceed", 2018, 445_000, "Сірий", "U5YH5512AJL345672", 112_000, "Бензин", "Хетчбек, перший власник."),
            C(15, 7, "X5", 2022, 3_150_000, "Чорний сапфір", "WBACR61020L456783", 47_000, "Дизель", "Двигун 3.0 d, пакет M Sport."),
            C(16, 8, "Model 3", 2024, 1_480_000, "Білий", "5YJ3E7EB1RF567894", 15_200, "Електро", "Long Range, автопілот."),
            C(17, 9, "CX-5", 2021, 1_050_000, "Червоний Soul Red", "JMZKFGW7A00678905", 56_300, "Бензин", "Повний привід, оригінальний пробіг."),
            C(18, 10, "Leaf", 2020, 520_000, "Блакитний", "SJNFAAZE1U0789016", 69_000, "Електро", "Батарея 40 кВт·год, стан батареї 87 %."));
    }

    private static Car C(int id, int brandId, string model, int year, decimal price, string color,
        string vin, int mileage, string fuel, string description) => new()
    {
        Id = id, BrandId = brandId, Model = model, Year = year, Price = price, Color = color,
        Vin = vin, Mileage = mileage, FuelType = fuel, Description = description, IsAvailable = true
    };
}
