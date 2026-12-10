using Microsoft.EntityFrameworkCore;
using RentalBlazor.Models;

namespace RentalBlazor.Data;

// Тестові дані з лабораторних №1 і №2, які потрапляють у міграцію через HasData
public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>().HasData(
            new Client { ClientId = 1, LastName = "Шевченко", FirstName = "Олександр", MiddleName = "Петрович", PassportSeries = "КВ", PassportNumber = "482913", City = "Київ", StreetAddress = "вул. Хрещатик, 22, кв. 14", Phone = "+380671234567" },
            new Client { ClientId = 2, LastName = "Коваленко", FirstName = "Ірина", MiddleName = "Володимирівна", PassportSeries = "МЕ", PassportNumber = "157034", City = "Київ", StreetAddress = "просп. Перемоги, 47, кв. 81", Phone = "+380501112233" },
            new Client { ClientId = 3, LastName = "Бондаренко", FirstName = "Андрій", MiddleName = "Миколайович", PassportSeries = "ТТ", PassportNumber = "903245", City = "Житомир", StreetAddress = "вул. Велика Бердичівська, 8, кв. 3", Phone = "+380931234890" },
            new Client { ClientId = 4, LastName = "Ткаченко", FirstName = "Наталія", MiddleName = "Сергіївна", PassportSeries = "КА", PassportNumber = "624710", City = "Київ", StreetAddress = "вул. Січових Стрільців, 61, кв. 7", Phone = "+380662345678" },
            new Client { ClientId = 5, LastName = "Кравченко", FirstName = "Дмитро", MiddleName = "Іванович", PassportSeries = "НК", PassportNumber = "310586", City = "Бровари", StreetAddress = "вул. Київська, 154, кв. 32", Phone = "+380973456789" },
            new Client { ClientId = 6, LastName = "Олійник", FirstName = "Марія", MiddleName = "Андріївна", PassportSeries = "ВК", PassportNumber = "775201", City = "Київ", StreetAddress = "вул. Антоновича, 112, кв. 45", Phone = "+380684567890" },
            new Client { ClientId = 7, LastName = "Мельник", FirstName = "Василь", MiddleName = "Григорович", PassportSeries = "МК", PassportNumber = "248619", City = "Ірпінь", StreetAddress = "вул. Університетська, 2, кв. 19", Phone = "+380635678901" },
            new Client { ClientId = 8, LastName = "Поліщук", FirstName = "Оксана", MiddleName = "Віталіївна", PassportSeries = "СО", PassportNumber = "531947", City = "Біла Церква", StreetAddress = "бульв. Олександрійський, 99, кв. 60", Phone = "+380996789012" },
            new Client { ClientId = 9, LastName = "Савченко", FirstName = "Юрій", MiddleName = "Олегович", PassportSeries = "КЕ", PassportNumber = "869372", City = "Київ", StreetAddress = "вул. Довженка, 10, кв. 112", Phone = "+380507890123" },
            new Client { ClientId = 10, LastName = "Гончаренко", FirstName = "Тетяна", MiddleName = "Михайлівна", PassportSeries = "ЕР", PassportNumber = "402158", City = "Бориспіль", StreetAddress = "вул. Головатого, 35", Phone = "+380678901234" });

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Name = "Перфоратор Bosch GBH 2-26", Description = "Перфоратор 800 Вт, SDS-plus, 3 режими роботи, кейс і набір бурів", Price = 6500m, DailyRate = 250m },
            new Product { ProductId = 2, Name = "Велосипед Trek Marlin 5", Description = "Гірський велосипед, рама 19\", 29\" колеса, гідравлічні гальма", Price = 22000m, DailyRate = 400m },
            new Product { ProductId = 3, Name = "Намет Tramp Lite Camp 4", Description = "Чотиримісний туристичний намет з тамбуром, вага 4,5 кг", Price = 7800m, DailyRate = 200m },
            new Product { ProductId = 4, Name = "Фотоапарат Canon EOS 250D", Description = "Дзеркальна камера 24,1 Мп з об'єктивом 18-55 мм і картою 64 ГБ", Price = 24000m, DailyRate = 600m },
            new Product { ProductId = 5, Name = "Мийка високого тиску Karcher K5", Description = "Мийка 2100 Вт, тиск до 145 бар, шланг 8 м, насадка для піни", Price = 12000m, DailyRate = 350m });

        modelBuilder.Entity<Rental>().HasData(
            new Rental { RentalId = 1, ClientId = 1, ProductId = 1, IssueDate = new DateOnly(2026, 3, 2), ReturnDate = new DateOnly(2026, 3, 5) },
            new Rental { RentalId = 2, ClientId = 2, ProductId = 2, IssueDate = new DateOnly(2026, 3, 3), ReturnDate = new DateOnly(2026, 3, 10) },
            new Rental { RentalId = 3, ClientId = 3, ProductId = 3, IssueDate = new DateOnly(2026, 3, 6), ReturnDate = new DateOnly(2026, 3, 9) },
            new Rental { RentalId = 4, ClientId = 1, ProductId = 4, IssueDate = new DateOnly(2026, 3, 12), ReturnDate = new DateOnly(2026, 3, 14) },
            new Rental { RentalId = 5, ClientId = 4, ProductId = 1, IssueDate = new DateOnly(2026, 3, 15), ReturnDate = new DateOnly(2026, 3, 17) },
            new Rental { RentalId = 6, ClientId = 5, ProductId = 5, IssueDate = new DateOnly(2026, 3, 20), ReturnDate = new DateOnly(2026, 3, 21) },
            new Rental { RentalId = 7, ClientId = 2, ProductId = 3, IssueDate = new DateOnly(2026, 4, 3), ReturnDate = new DateOnly(2026, 4, 6) },
            new Rental { RentalId = 8, ClientId = 6, ProductId = 2, IssueDate = new DateOnly(2026, 4, 10), ReturnDate = new DateOnly(2026, 4, 15) },
            new Rental { RentalId = 9, ClientId = 3, ProductId = 4, IssueDate = new DateOnly(2026, 4, 18), ReturnDate = new DateOnly(2026, 4, 20) },
            new Rental { RentalId = 10, ClientId = 4, ProductId = 5, IssueDate = new DateOnly(2026, 5, 1), ReturnDate = new DateOnly(2026, 5, 4) },
            new Rental { RentalId = 11, ClientId = 5, ProductId = 2, IssueDate = new DateOnly(2026, 5, 8), ReturnDate = new DateOnly(2026, 5, 12) },
            new Rental { RentalId = 12, ClientId = 7, ProductId = 1, IssueDate = new DateOnly(2026, 5, 15), ReturnDate = new DateOnly(2026, 5, 16) },
            new Rental { RentalId = 13, ClientId = 1, ProductId = 3, IssueDate = new DateOnly(2026, 6, 5), ReturnDate = new DateOnly(2026, 6, 8) },
            new Rental { RentalId = 14, ClientId = 8, ProductId = 4, IssueDate = new DateOnly(2026, 6, 10), ReturnDate = new DateOnly(2026, 6, 13) },
            new Rental { RentalId = 15, ClientId = 3, ProductId = 5, IssueDate = new DateOnly(2026, 7, 1), ReturnDate = new DateOnly(2026, 7, 2) },
            new Rental { RentalId = 16, ClientId = 5, ProductId = 1, IssueDate = new DateOnly(2026, 11, 28), ReturnDate = null },
            new Rental { RentalId = 17, ClientId = 9, ProductId = 2, IssueDate = new DateOnly(2026, 12, 5), ReturnDate = null });
    }
}
