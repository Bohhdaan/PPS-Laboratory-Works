using System.Data;
using System.Text;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace RentalApp;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        try
        {
            var database = new RentalDatabase(ReadConnectionString());

            if (database.CreateIfNotExists(Path.Combine(AppContext.BaseDirectory, "Database")))
            {
                Console.WriteLine("Базу даних створено та заповнено тестовими даними.");
            }

            RunMenu(database);
        }
        catch (SqliteException ex)
        {
            Console.WriteLine($"Помилка бази даних: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка читання файлу: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Помилка у файлі appsettings.json: {ex.Message}");
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("У файлі appsettings.json немає параметра ConnectionString.");
        }
    }

    private static string ReadConnectionString()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("ConnectionString").GetString()!;
    }

    private static void RunMenu(RentalDatabase database)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("===== ПРОКАТ ТОВАРІВ =====");
            Console.WriteLine("1. Список клієнтів");
            Console.WriteLine("2. Список товарів");
            Console.WriteLine("3. Усі записи прокату");
            Console.WriteLine("4. Хто орендував вибраний товар");
            Console.WriteLine("5. Історія прокатів вибраного клієнта");
            Console.WriteLine("6. Клієнти з двома і більше прокатами");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    PrintTable("Клієнти", database.GetClients());
                    break;
                case "2":
                    PrintTable("Товари", database.GetProducts());
                    break;
                case "3":
                    PrintTable("Усі записи прокату", database.GetAllRentals());
                    break;
                case "4":
                    PrintTable("Товари", database.GetProducts());
                    var productId = ReadId("Введіть ID товару: ");
                    PrintTable("Прокат вибраного товару", database.GetRentalsByProduct(productId));
                    break;
                case "5":
                    PrintTable("Клієнти", database.GetClients());
                    var clientId = ReadId("Введіть ID клієнта: ");
                    PrintTable("Прокати вибраного клієнта", database.GetRentalsByClient(clientId));
                    break;
                case "6":
                    PrintTable("Клієнти з двома і більше прокатами", database.GetRegularClients(2));
                    break;
                case "0":
                case null:
                    return;
                default:
                    Console.WriteLine("Невідомий пункт меню.");
                    break;
            }
        }
    }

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

    private static void PrintTable(string title, DataTable table)
    {
        Console.WriteLine($"--- {title} ---");

        if (table.Rows.Count == 0)
        {
            Console.WriteLine("Записів не знайдено.");
            return;
        }

        var widths = new int[table.Columns.Count];
        for (int i = 0; i < table.Columns.Count; i++)
        {
            widths[i] = table.Columns[i].ColumnName.Length;
            foreach (DataRow row in table.Rows)
            {
                widths[i] = Math.Max(widths[i], row[i].ToString()!.Length);
            }
        }

        var header = table.Columns.Cast<DataColumn>().Select((column, i) => column.ColumnName.PadRight(widths[i]));
        Console.WriteLine(string.Join(" | ", header));
        Console.WriteLine(string.Join("-+-", widths.Select(width => new string('-', width))));

        foreach (DataRow row in table.Rows)
        {
            var cells = row.ItemArray.Select((value, i) => value!.ToString()!.PadRight(widths[i]));
            Console.WriteLine(string.Join(" | ", cells));
        }

        Console.WriteLine($"Усього записів: {table.Rows.Count}");
    }
}
