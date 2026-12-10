using System.Data;
using Microsoft.Data.Sqlite;

namespace RentalApp;

public class RentalDatabase
{
    private readonly string _connectionString;

    public RentalDatabase(string connectionString)
    {
        _connectionString = connectionString;
    }

    // Створює файл БД, таблиці й тестові дані, якщо бази ще немає
    public bool CreateIfNotExists(string scriptsFolder)
    {
        var dataSource = new SqliteConnectionStringBuilder(_connectionString).DataSource;
        if (File.Exists(dataSource) && new FileInfo(dataSource).Length > 0)
        {
            return false;
        }

        string[] scripts = { "01_create_database.sql", "02_create_tables.sql", "03_insert_data.sql" };

        // Скрипти читаються до відкриття з'єднання, щоб не залишити порожній файл БД
        var sqlTexts = scripts.Select(script => File.ReadAllText(Path.Combine(scriptsFolder, script))).ToList();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        foreach (var sql in sqlTexts)
        {
            using var command = new SqliteCommand(sql, connection, transaction);
            command.ExecuteNonQuery();
        }

        transaction.Commit();
        return true;
    }

    public DataTable GetClients()
    {
        const string sql = @"
            SELECT ClientId AS 'ID',
                   LastName || ' ' || FirstName || ' ' || MiddleName AS 'ПІБ',
                   PassportSeries || ' ' || PassportNumber AS 'Паспорт',
                   'м. ' || City || ', ' || StreetAddress AS 'Адреса',
                   Phone AS 'Телефон'
            FROM Clients
            ORDER BY ClientId";

        return ExecuteQuery(sql);
    }

    public DataTable GetProducts()
    {
        const string sql = @"
            SELECT ProductId AS 'ID',
                   Name AS 'Назва',
                   Description AS 'Опис',
                   printf('%.2f', Price) AS 'Вартість, грн',
                   printf('%.2f', DailyRate) AS 'За добу, грн'
            FROM Products
            ORDER BY ProductId";

        return ExecuteQuery(sql);
    }

    public DataTable GetAllRentals()
    {
        return ExecuteQuery(RentalsSelect + " ORDER BY r.IssueDate");
    }

    public DataTable GetRentalsByProduct(int productId)
    {
        return ExecuteQuery(RentalsSelect + " WHERE r.ProductId = @productId ORDER BY r.IssueDate",
            new SqliteParameter("@productId", productId));
    }

    public DataTable GetRentalsByClient(int clientId)
    {
        return ExecuteQuery(RentalsSelect + " WHERE r.ClientId = @clientId ORDER BY r.IssueDate",
            new SqliteParameter("@clientId", clientId));
    }

    public DataTable GetRegularClients(int minRentals)
    {
        const string sql = @"
            SELECT c.ClientId AS 'ID',
                   c.LastName || ' ' || c.FirstName || ' ' || c.MiddleName AS 'ПІБ',
                   c.Phone AS 'Телефон',
                   COUNT(r.RentalId) AS 'Кількість прокатів'
            FROM Clients c
            JOIN Rentals r ON r.ClientId = c.ClientId
            GROUP BY c.ClientId, c.LastName, c.FirstName, c.MiddleName, c.Phone
            HAVING COUNT(r.RentalId) >= @minRentals
            ORDER BY COUNT(r.RentalId) DESC, c.LastName";

        return ExecuteQuery(sql, new SqliteParameter("@minRentals", minRentals));
    }

    // Загальна частина запиту прокатів: JOIN трьох таблиць
    private const string RentalsSelect = @"
        SELECT r.RentalId AS '№',
               c.LastName || ' ' || c.FirstName || ' ' || c.MiddleName AS 'Клієнт',
               p.Name AS 'Товар',
               r.IssueDate AS 'Дата видачі',
               COALESCE(r.ReturnDate, 'не повернено') AS 'Дата повернення',
               printf('%.2f', p.DailyRate) AS 'За добу, грн',
               CASE WHEN r.ReturnDate IS NULL THEN '—'
                    ELSE CAST(MAX(1, julianday(r.ReturnDate) - julianday(r.IssueDate)) AS INTEGER) END AS 'Діб',
               CASE WHEN r.ReturnDate IS NULL THEN '—'
                    ELSE printf('%.2f', MAX(1, julianday(r.ReturnDate) - julianday(r.IssueDate)) * p.DailyRate) END AS 'Сума, грн'
        FROM Rentals r
        JOIN Clients c ON c.ClientId = r.ClientId
        JOIN Products p ON p.ProductId = r.ProductId";

    private DataTable ExecuteQuery(string sql, params SqliteParameter[] parameters)
    {
        var table = new DataTable();

        using var connection = new SqliteConnection(_connectionString);
        using var command = new SqliteCommand(sql, connection);
        command.Parameters.AddRange(parameters);

        connection.Open();
        using var reader = command.ExecuteReader();

        for (int i = 0; i < reader.FieldCount; i++)
        {
            table.Columns.Add(reader.GetName(i), typeof(string));
        }

        while (reader.Read())
        {
            var row = table.NewRow();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[i] = reader.IsDBNull(i) ? "" : reader.GetValue(i).ToString();
            }
            table.Rows.Add(row);
        }

        return table;
    }
}
