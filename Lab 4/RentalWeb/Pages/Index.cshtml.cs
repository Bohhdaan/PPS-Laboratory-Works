using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;

namespace RentalWeb.Pages;

public class IndexModel : PageModel
{
    private readonly RentalContext _context;

    public IndexModel(RentalContext context)
    {
        _context = context;
    }

    public int ClientsCount { get; private set; }
    public int ProductsCount { get; private set; }
    public int RentalsCount { get; private set; }
    public int ActiveRentalsCount { get; private set; }
    public List<RegularClient> RegularClients { get; private set; } = new();

    public record RegularClient(int ClientId, string FullName, string Phone, int RentalsCount);

    public async Task OnGetAsync()
    {
        ClientsCount = await _context.Clients.CountAsync();
        ProductsCount = await _context.Products.CountAsync();
        RentalsCount = await _context.Rentals.CountAsync();
        ActiveRentalsCount = await _context.Rentals.CountAsync(r => r.ReturnDate == null);

        RegularClients = await _context.Clients
            .Where(c => c.Rentals.Count >= 2)
            .OrderByDescending(c => c.Rentals.Count)
            .ThenBy(c => c.LastName)
            .Select(c => new RegularClient(c.ClientId, c.LastName + " " + c.FirstName + " " + c.MiddleName,
                c.Phone, c.Rentals.Count))
            .ToListAsync();
    }
}
