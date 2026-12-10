using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace RentalMaui.Services;

// Виконує операцію з базою і показує зрозуміле повідомлення, якщо сталася помилка
public static class SafeDb
{
    public static async Task<bool> RunAsync(Page page, Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex) when (ex is DbUpdateException or SqliteException or InvalidOperationException)
        {
            await page.DisplayAlertAsync("Помилка бази даних",
                $"Не вдалося виконати операцію.\n{ex.GetBaseException().Message}", "OK");
            return false;
        }
    }
}
