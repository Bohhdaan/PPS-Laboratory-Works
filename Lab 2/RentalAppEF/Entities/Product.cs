namespace RentalAppEF.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public decimal DailyRate { get; set; }

    public List<Rental> Rentals { get; set; } = new();
}
