using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Rentals;

public class IndexModel : PageModel
{
    private readonly RentalContext _context;

    public IndexModel(RentalContext context)
    {
        _context = context;
    }

    public List<Rental> Rentals { get; private set; } = new();
    public string? Filter { get; private set; }

    // Фільтри з рядка запиту: /Rentals?clientId=1, /Rentals?productId=2, /Rentals?active=true
    public async Task OnGetAsync(int? clientId, int? productId, bool? active)
    {
        var query = _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .AsQueryable();

        if (clientId is not null)
        {
            query = query.Where(r => r.ClientId == clientId);
            Filter = (await _context.Clients.FindAsync(clientId))?.FullName;
        }

        if (productId is not null)
        {
            query = query.Where(r => r.ProductId == productId);
            Filter = (await _context.Products.FindAsync(productId))?.Name;
        }

        if (active == true)
        {
            query = query.Where(r => r.ReturnDate == null);
            Filter = "товари, які зараз у прокаті";
        }

        Rentals = await query
            .OrderBy(r => r.IssueDate)
            .ThenBy(r => r.RentalId)
            .ToListAsync();
    }
}
