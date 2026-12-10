using Microsoft.EntityFrameworkCore;
using RentalMaui.Data;
using RentalMaui.Pages;
using RentalMaui.Services;

namespace RentalMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // База SQLite зберігається в папці даних застосунку, тому дані не зникають після перезапуску
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "rental_maui.db");
        builder.Services.AddDbContextFactory<RentalContext>(options => options.UseSqlite($"Data Source={databasePath}"));
        builder.Services.AddSingleton<RentalRules>();

        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<ClientsPage>();
        builder.Services.AddTransient<ClientEditPage>();
        builder.Services.AddTransient<ProductsPage>();
        builder.Services.AddTransient<ProductEditPage>();
        builder.Services.AddTransient<RentalsPage>();
        builder.Services.AddTransient<RentalEditPage>();

        var app = builder.Build();

        // Створює таблиці й тестові дані (10 клієнтів, 5 товарів, 17 прокатів) під час першого запуску
        using (var context = app.Services.GetRequiredService<IDbContextFactory<RentalContext>>().CreateDbContext())
        {
            context.Database.EnsureCreated();
        }

        return app;
    }
}
