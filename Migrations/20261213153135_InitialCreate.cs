using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarShop.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FoundedYear = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Model = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Vin = table.Column<string>(type: "nchar(17)", fixedLength: true, maxLength: 17, nullable: false),
                    Mileage = table.Column<int>(type: "int", nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cars_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "Country", "FoundedYear", "Name", "Website" },
                values: new object[,]
                {
                    { 1, "Японія", 1937, "Toyota", "https://www.toyota.ua" },
                    { 2, "Німеччина", 1937, "Volkswagen", "https://www.vw.com.ua" },
                    { 3, "Чехія", 1895, "Škoda", "https://www.skoda-auto.ua" },
                    { 4, "Франція", 1899, "Renault", "https://www.renault.ua" },
                    { 5, "Південна Корея", 1967, "Hyundai", "https://www.hyundai.com.ua" },
                    { 6, "Південна Корея", 1944, "Kia", "https://www.kia.com/ua" },
                    { 7, "Німеччина", 1916, "BMW", "https://www.bmw.ua" },
                    { 8, "США", 2003, "Tesla", "https://www.tesla.com" },
                    { 9, "Японія", 1920, "Mazda", "https://www.mazda.ua" },
                    { 10, "Японія", 1933, "Nissan", "https://www.nissan.ua" }
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "BrandId", "Color", "Description", "FuelType", "IsAvailable", "Mileage", "Model", "Price", "Vin", "Year" },
                values: new object[,]
                {
                    { 1, 1, "Білий", "Новий автомобіль, гібридна силова установка 1.8 л.", "Гібрид", true, 0, "Corolla", 1185000m, "JTDB4MEE0S3012345", 2025 },
                    { 2, 1, "Сірий металік", "Повний привід, один власник, сервісна книжка.", "Гібрид", true, 28500, "RAV4", 1540000m, "JTMW43FV5PD123456", 2023 },
                    { 3, 1, "Чорний", "Двигун 2.5 л, шкіряний салон.", "Бензин", true, 61000, "Camry", 1210000m, "4T1B11HK7MU234567", 2021 },
                    { 4, 2, "Синій", "Двигун 2.0 TDI, механічна коробка передач.", "Дизель", true, 74300, "Golf", 715000m, "WVWZZZCDZLW345678", 2020 },
                    { 5, 2, "Білий перламутр", "Новий кросовер, комплектація Life.", "Бензин", true, 0, "Tiguan", 1620000m, "WVGZZZ5NZSW456789", 2025 },
                    { 6, 2, "Сріблястий", "Запас ходу до 520 км.", "Електро", true, 9800, "ID.4", 1350000m, "WVGZZZE2ZRP567890", 2024 },
                    { 7, 3, "Зелений", "Ліфтбек, двигун 1.4 TSI, DSG.", "Бензин", true, 42000, "Octavia", 905000m, "TMBJR7NX6NY678901", 2022 },
                    { 8, 3, "Чорний", "Сім місць, повний привід.", "Дизель", true, 0, "Kodiaq", 1890000m, "TMBLJ9NS1T0789012", 2026 },
                    { 9, 4, "Помаранчевий", "Заводське газобалонне обладнання.", "Газ/бензин", true, 12400, "Duster", 765000m, "VF1HJD20X72890123", 2024 },
                    { 10, 4, "Червоний", "Універсал, економна витрата.", "Дизель", true, 98000, "Megane", 455000m, "VF1RFB00X61901234", 2019 },
                    { 11, 5, "Сірий", "Новий автомобіль від офіційного дилера.", "Гібрид", true, 0, "Tucson", 1420000m, "TMAJ381AASJ012345", 2025 },
                    { 12, 5, "Білий", "Седан, автоматична коробка передач.", "Бензин", true, 38700, "Elantra", 820000m, "KMHLM41AANU123450", 2022 },
                    { 13, 6, "Синій металік", "Комплектація Prestige, камера 360°.", "Бензин", true, 25600, "Sportage", 1260000m, "U5YPK81ABPL234561", 2023 },
                    { 14, 6, "Сірий", "Хетчбек, перший власник.", "Бензин", true, 112000, "Ceed", 445000m, "U5YH5512AJL345672", 2018 },
                    { 15, 7, "Чорний сапфір", "Двигун 3.0 d, пакет M Sport.", "Дизель", true, 47000, "X5", 3150000m, "WBACR61020L456783", 2022 },
                    { 16, 8, "Білий", "Long Range, автопілот.", "Електро", true, 15200, "Model 3", 1480000m, "5YJ3E7EB1RF567894", 2024 },
                    { 17, 9, "Червоний Soul Red", "Повний привід, оригінальний пробіг.", "Бензин", true, 56300, "CX-5", 1050000m, "JMZKFGW7A00678905", 2021 },
                    { 18, 10, "Блакитний", "Батарея 40 кВт·год, стан батареї 87 %.", "Електро", true, 69000, "Leaf", 520000m, "SJNFAAZE1U0789016", 2020 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Name",
                table: "Brands",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cars_BrandId",
                table: "Cars",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Cars_Vin",
                table: "Cars",
                column: "Vin",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");

            migrationBuilder.DropTable(
                name: "Brands");
        }
    }
}
