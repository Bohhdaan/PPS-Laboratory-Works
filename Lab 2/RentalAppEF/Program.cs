using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RentalAppEF.Data;
using RentalAppEF.Entities;

namespace RentalAppEF;

public static class Program
{
    private static readonly string[] RentalHeaders =
        { "№", "Клієнт", "Товар", "Дата видачі", "Дата повернення", "За добу, грн", "Діб", "Сума, грн" };

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            using (var context = new RentalContext())
            {
                // Створює БД або доводить її схему до останньої міграції
                context.Database.Migrate();
            }

            RunMenu();
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException)
        {
            Console.WriteLine($"Помилка бази даних: {ex.GetBaseException().Message}");
        }
        catch (Exception ex) when (ex is IOException or JsonException or KeyNotFoundException)
        {
            Console.WriteLine($"Помилка у файлі appsettings.json: {ex.Message}");
        }
    }

    private static void RunMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== ПРОКАТ ТОВАРІВ (EF Core) =====");
            Console.WriteLine("1. Список клієнтів");
            Console.WriteLine("2. Список товарів");
            Console.WriteLine("3. Усі записи прокату");
            Console.WriteLine("4. Хто орендував вибраний товар");
            Console.WriteLine("5. Історія прокатів вибраного клієнта");
            Console.WriteLine("6. Клієнти з двома і більше прокатами");
            Console.WriteLine("7. Оформити повернення товару");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ShowClients(); break;
                case "2": ShowProducts(); break;
                case "3": ShowAllRentals(); break;
                case "4": ShowRentalsByProduct(); break;
                case "5": ShowRentalsByClient(); break;
                case "6": ShowRegularClients(2); break;
                case "7": ReturnProduct(); break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
    }

    private static void ShowClients()
    {
        using var context = new RentalContext();

        var clients = context.Clients
            .AsNoTracking()
            .OrderBy(c => c.ClientId)
            .ToList();

        PrintTable("Клієнти",
            new[] { "ID", "ПІБ", "Паспорт", "Адреса", "Телефон" },
            clients.Select(c => new[]
            {
                c.ClientId.ToString(), c.FullName, $"{c.PassportSeries} {c.PassportNumber}",
                $"м. {c.City}, {c.StreetAddress}", c.Phone
            }));
    }

    private static void ShowProducts()
    {
        using var context = new RentalContext();

        var products = context.Products
            .AsNoTracking()
            .OrderBy(p => p.ProductId)
            .ToList();

        PrintTable("Товари",
            new[] { "ID", "Назва", "Опис", "Вартість, грн", "За добу, грн" },
            products.Select(p => new[]
            {
                p.ProductId.ToString(), p.Name, p.Description, FormatMoney(p.Price), FormatMoney(p.DailyRate)
            }));
    }

    private static void ShowAllRentals()
    {
        using var context = new RentalContext();

        var rentals = context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .OrderBy(r => r.IssueDate)
            .ThenBy(r => r.RentalId)
            .ToList();

        PrintTable("Усі записи прокату", RentalHeaders, rentals.Select(ToRow));
    }

    private static void ShowRentalsByProduct()
    {
        ShowProducts();
        var productId = ReadId("Введіть ID товару: ");

        using var context = new RentalContext();

        var product = context.Products.AsNoTracking().FirstOrDefault(p => p.ProductId == productId);
        if (product is null)
        {
            Console.WriteLine("Товар з таким ID не знайдено.");
            return;
        }

        var rentals = context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.ProductId == productId)
            .OrderBy(r => r.IssueDate)
            .ToList();

        PrintTable($"Прокат товару «{product.Name}»", RentalHeaders, rentals.Select(ToRow));
    }

    private static void ShowRentalsByClient()
    {
        ShowClients();
        var clientId = ReadId("Введіть ID клієнта: ");

        using var context = new RentalContext();

        var client = context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .ThenInclude(r => r.Product)
            .FirstOrDefault(c => c.ClientId == clientId);

        if (client is null)
        {
            Console.WriteLine("Клієнта з таким ID не знайдено.");
            return;
        }

        PrintTable($"Прокати клієнта {client.FullName}", RentalHeaders,
            client.Rentals.OrderBy(r => r.IssueDate).Select(ToRow));
    }

    private static void ShowRegularClients(int minRentals)
    {
        using var context = new RentalContext();

        var clients = context.Clients
            .Where(c => c.Rentals.Count >= minRentals)
            .OrderByDescending(c => c.Rentals.Count)
            .ThenBy(c => c.LastName)
            .Select(c => new { c.ClientId, c.LastName, c.FirstName, c.MiddleName, c.Phone, RentalsCount = c.Rentals.Count })
            .ToList();

        PrintTable("Клієнти з двома і більше прокатами",
            new[] { "ID", "ПІБ", "Телефон", "Кількість прокатів" },
            clients.Select(c => new[]
            {
                c.ClientId.ToString(), $"{c.LastName} {c.FirstName} {c.MiddleName}", c.Phone, c.RentalsCount.ToString()
            }));
    }

    private static void ReturnProduct()
    {
        using var context = new RentalContext();

        var openRentals = context.Rentals
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.ReturnDate == null)
            .OrderBy(r => r.RentalId)
            .ToList();

        PrintTable("Товари, які ще не повернено", RentalHeaders, openRentals.Select(ToRow));
        if (openRentals.Count == 0)
        {
            return;
        }

        var rentalId = ReadId("Введіть № прокату: ");
        var rental = openRentals.FirstOrDefault(r => r.RentalId == rentalId);
        if (rental is null)
        {
            Console.WriteLine("Відкритого прокату з таким номером немає.");
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (today < rental.IssueDate)
        {
            Console.WriteLine("Дата повернення не може бути раніше дати видачі.");
            return;
        }

        Console.WriteLine($"Стан сутності до змін: {context.Entry(rental).State}");
        rental.ReturnDate = today;
        context.ChangeTracker.DetectChanges();
        Console.WriteLine($"Стан сутності після зміни: {context.Entry(rental).State}");

        context.SaveChanges();
        Console.WriteLine($"Стан сутності після SaveChanges: {context.Entry(rental).State}");
        Console.WriteLine($"Товар повернено. Діб: {rental.Days}, до сплати: {FormatMoney(rental.Cost!.Value)} грн.");
    }

    private static string[] ToRow(Rental r) => new[]
    {
        r.RentalId.ToString(),
        r.Client.FullName,
        r.Product.Name,
        FormatDate(r.IssueDate),
        r.ReturnDate is null ? "не повернено" : FormatDate(r.ReturnDate.Value),
        FormatMoney(r.Product.DailyRate),
        r.Days?.ToString() ?? "—",
        r.Cost is null ? "—" : FormatMoney(r.Cost.Value)
    };

    private static string FormatMoney(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string FormatDate(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static int ReadId(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (input is null)
            {
                return 0;
            }
            if (int.TryParse(input, out var id) && id > 0)
            {
                Console.WriteLine();
                return id;
            }
            Console.WriteLine("Потрібно ввести додатне ціле число.");
        }
    }

    private static void PrintTable(string title, string[] headers, IEnumerable<string[]> rows)
    {
        var data = rows.ToList();
        Console.WriteLine($"--- {title} ---");

        if (data.Count == 0)
        {
            Console.WriteLine("Записів не знайдено.");
            return;
        }

        var widths = headers.Select((header, i) => Math.Max(header.Length, data.Max(row => row[i].Length))).ToArray();

        Console.WriteLine(string.Join(" | ", headers.Select((header, i) => header.PadRight(widths[i]))));
        Console.WriteLine(string.Join("-+-", widths.Select(width => new string('-', width))));

        foreach (var row in data)
        {
            Console.WriteLine(string.Join(" | ", row.Select((cell, i) => cell.PadRight(widths[i]))));
        }

        Console.WriteLine($"Усього записів: {data.Count}");
    }
}
