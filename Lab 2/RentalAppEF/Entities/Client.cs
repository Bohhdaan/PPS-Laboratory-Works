namespace RentalAppEF.Entities;

public class Client
{
    public int ClientId { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string PassportSeries { get; set; } = "";
    public string PassportNumber { get; set; } = "";
    public string City { get; set; } = "";
    public string StreetAddress { get; set; } = "";
    public string Phone { get; set; } = "";

    public List<Rental> Rentals { get; set; } = new();

    public string FullName => $"{LastName} {FirstName} {MiddleName}";
}
