namespace RentalMvc.Models;

public class HomeViewModel
{
    public int ClientsCount { get; set; }
    public int ProductsCount { get; set; }
    public int RentalsCount { get; set; }
    public int ActiveRentalsCount { get; set; }
    public List<RegularClient> RegularClients { get; set; } = new();
}

public class RegularClient
{
    public int ClientId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public int RentalsCount { get; set; }
}
