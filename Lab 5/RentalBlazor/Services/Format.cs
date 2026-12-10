using System.Globalization;

namespace RentalBlazor.Services;

public static class Format
{
    public static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    public static string Money(decimal? value) => value is null ? "—" : Money(value.Value);

    public static string Date(DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
}
