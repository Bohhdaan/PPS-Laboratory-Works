using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;

namespace RentalMvc.Tests;

// База SQLite у пам'яті з тими самими тестовими даними, що й у застосунку
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public RentalContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RentalContext>()
            .UseSqlite(_connection)
            .Options;

        return new RentalContext(options);
    }

    public static T WithTempData<T>(T controller) where T : Controller
    {
        controller.TempData = new TempDataDictionary(new DefaultHttpContext(), new MemoryTempDataProvider());
        return controller;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private sealed class MemoryTempDataProvider : ITempDataProvider
    {
        private IDictionary<string, object> _values = new Dictionary<string, object>();

        public IDictionary<string, object> LoadTempData(HttpContext context) => _values;

        public void SaveTempData(HttpContext context, IDictionary<string, object> values) => _values = values;
    }
}
