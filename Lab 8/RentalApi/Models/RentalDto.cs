namespace RentalApi.Models;

// Відповідь API для запису прокату: поля прокату + дані клієнта і товару, без циклічних посилань
public record RentalDto(
    int RentalId,
    int ClientId,
    string ClientName,
    int ProductId,
    string ProductName,
    DateOnly IssueDate,
    DateOnly? ReturnDate,
    decimal DailyRate,
    int? Days,
    decimal? Cost)
{
    public static RentalDto From(Rental r) => new(
        r.RentalId, r.ClientId, r.Client.FullName, r.ProductId, r.Product.Name,
        r.IssueDate, r.ReturnDate, r.Product.DailyRate, r.Days, r.Cost);
}
