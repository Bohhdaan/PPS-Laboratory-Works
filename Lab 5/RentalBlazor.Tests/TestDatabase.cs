using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using RentalBlazor.Data;

namespace RentalBlazor.Tests;

// Окрема тимчасова база SQLite з тестовими даними для кожного тесту
public sealed class TestDatabase : IDbContextFactory<RentalContext>, IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"rental_blazor_test_{Guid.NewGuid():N}.db");
    private readonly DbContextOptions<RentalContext> _options;

    public TestDatabase()
    {
        _options = new DbContextOptionsBuilder<RentalContext>().UseSqlite($"Data Source={_path}").Options;
        using var context = CreateDbContext();
        context.Database.Migrate();
    }

    public RentalContext CreateDbContext() => new(_options);

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        File.Delete(_path);
    }
}
