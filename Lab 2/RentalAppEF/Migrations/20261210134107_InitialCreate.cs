using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RentalAppEF.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    ClientId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    MiddleName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PassportSeries = table.Column<string>(type: "TEXT", maxLength: 2, nullable: false),
                    PassportNumber = table.Column<string>(type: "TEXT", maxLength: 6, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    StreetAddress = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Phone = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.ClientId);
                    table.CheckConstraint("CK_Clients_PassportNumber", "length(\"PassportNumber\") = 6 AND \"PassportNumber\" NOT GLOB '*[^0-9]*'");
                    table.CheckConstraint("CK_Clients_Phone", "\"Phone\" GLOB '+380[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    DailyRate = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.CheckConstraint("CK_Products_DailyRate", "CAST(\"DailyRate\" AS REAL) > 0");
                    table.CheckConstraint("CK_Products_Price", "CAST(\"Price\" AS REAL) > 0");
                });

            migrationBuilder.CreateTable(
                name: "Rentals",
                columns: table => new
                {
                    RentalId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IssueDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    ReturnDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    ClientId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProductId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rentals", x => x.RentalId);
                    table.CheckConstraint("CK_Rentals_Dates", "\"ReturnDate\" IS NULL OR \"ReturnDate\" >= \"IssueDate\"");
                    table.ForeignKey(
                        name: "FK_Rentals_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Rentals_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "ClientId", "City", "FirstName", "LastName", "MiddleName", "PassportNumber", "PassportSeries", "Phone", "StreetAddress" },
                values: new object[,]
                {
                    { 1, "Київ", "Олександр", "Шевченко", "Петрович", "482913", "КВ", "+380671234567", "вул. Хрещатик, 22, кв. 14" },
                    { 2, "Київ", "Ірина", "Коваленко", "Володимирівна", "157034", "МЕ", "+380501112233", "просп. Перемоги, 47, кв. 81" },
                    { 3, "Житомир", "Андрій", "Бондаренко", "Миколайович", "903245", "ТТ", "+380931234890", "вул. Велика Бердичівська, 8, кв. 3" },
                    { 4, "Київ", "Наталія", "Ткаченко", "Сергіївна", "624710", "КА", "+380662345678", "вул. Січових Стрільців, 61, кв. 7" },
                    { 5, "Бровари", "Дмитро", "Кравченко", "Іванович", "310586", "НК", "+380973456789", "вул. Київська, 154, кв. 32" },
                    { 6, "Київ", "Марія", "Олійник", "Андріївна", "775201", "ВК", "+380684567890", "вул. Антоновича, 112, кв. 45" },
                    { 7, "Ірпінь", "Василь", "Мельник", "Григорович", "248619", "МК", "+380635678901", "вул. Університетська, 2, кв. 19" },
                    { 8, "Біла Церква", "Оксана", "Поліщук", "Віталіївна", "531947", "СО", "+380996789012", "бульв. Олександрійський, 99, кв. 60" },
                    { 9, "Київ", "Юрій", "Савченко", "Олегович", "869372", "КЕ", "+380507890123", "вул. Довженка, 10, кв. 112" },
                    { 10, "Бориспіль", "Тетяна", "Гончаренко", "Михайлівна", "402158", "ЕР", "+380678901234", "вул. Головатого, 35" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "DailyRate", "Description", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 250m, "Перфоратор 800 Вт, SDS-plus, 3 режими роботи, кейс і набір бурів", "Перфоратор Bosch GBH 2-26", 6500m },
                    { 2, 400m, "Гірський велосипед, рама 19\", 29\" колеса, гідравлічні гальма", "Велосипед Trek Marlin 5", 22000m },
                    { 3, 200m, "Чотиримісний туристичний намет з тамбуром, вага 4,5 кг", "Намет Tramp Lite Camp 4", 7800m },
                    { 4, 600m, "Дзеркальна камера 24,1 Мп з об'єктивом 18-55 мм і картою 64 ГБ", "Фотоапарат Canon EOS 250D", 24000m },
                    { 5, 350m, "Мийка 2100 Вт, тиск до 145 бар, шланг 8 м, насадка для піни", "Мийка високого тиску Karcher K5", 12000m }
                });

            migrationBuilder.InsertData(
                table: "Rentals",
                columns: new[] { "RentalId", "ClientId", "IssueDate", "ProductId", "ReturnDate" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2026, 3, 2), 1, new DateOnly(2026, 3, 5) },
                    { 2, 2, new DateOnly(2026, 3, 3), 2, new DateOnly(2026, 3, 10) },
                    { 3, 3, new DateOnly(2026, 3, 6), 3, new DateOnly(2026, 3, 9) },
                    { 4, 1, new DateOnly(2026, 3, 12), 4, new DateOnly(2026, 3, 14) },
                    { 5, 4, new DateOnly(2026, 3, 15), 1, new DateOnly(2026, 3, 17) },
                    { 6, 5, new DateOnly(2026, 3, 20), 5, new DateOnly(2026, 3, 21) },
                    { 7, 2, new DateOnly(2026, 4, 3), 3, new DateOnly(2026, 4, 6) },
                    { 8, 6, new DateOnly(2026, 4, 10), 2, new DateOnly(2026, 4, 15) },
                    { 9, 3, new DateOnly(2026, 4, 18), 4, new DateOnly(2026, 4, 20) },
                    { 10, 4, new DateOnly(2026, 5, 1), 5, new DateOnly(2026, 5, 4) },
                    { 11, 5, new DateOnly(2026, 5, 8), 2, new DateOnly(2026, 5, 12) },
                    { 12, 7, new DateOnly(2026, 5, 15), 1, new DateOnly(2026, 5, 16) },
                    { 13, 1, new DateOnly(2026, 6, 5), 3, new DateOnly(2026, 6, 8) },
                    { 14, 8, new DateOnly(2026, 6, 10), 4, new DateOnly(2026, 6, 13) },
                    { 15, 3, new DateOnly(2026, 7, 1), 5, new DateOnly(2026, 7, 2) },
                    { 16, 5, new DateOnly(2026, 11, 28), 1, null },
                    { 17, 9, new DateOnly(2026, 12, 5), 2, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_PassportSeries_PassportNumber",
                table: "Clients",
                columns: new[] { "PassportSeries", "PassportNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Phone",
                table: "Clients",
                column: "Phone",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Name",
                table: "Products",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_ClientId",
                table: "Rentals",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Rentals_ProductId",
                table: "Rentals",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Rentals");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
