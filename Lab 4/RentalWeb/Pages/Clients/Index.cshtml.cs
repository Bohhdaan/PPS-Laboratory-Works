using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly RentalContext _context;

    public IndexModel(RentalContext context)
    {
        _context = context;
    }

    public List<Client> Clients { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Clients = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();
    }
}
