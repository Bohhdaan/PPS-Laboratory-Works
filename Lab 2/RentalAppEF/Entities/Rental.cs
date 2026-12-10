namespace RentalAppEF.Entities;

public class Rental
{
    public int RentalId { get; set; }
    public DateOnly IssueDate { get; set; }
    public DateOnly? ReturnDate { get; set; }

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    // Кількість діб і сума не зберігаються в БД, а обчислюються
    public int? Days => ReturnDate is null ? null : Math.Max(1, ReturnDate.Value.DayNumber - IssueDate.DayNumber);

    public decimal? Cost => Days * Product.DailyRate;
}
