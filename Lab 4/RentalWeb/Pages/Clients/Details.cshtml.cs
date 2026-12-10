using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Clients;

public class DetailsModel : PageModel
{
    private readonly RentalContext _context;

    public DetailsModel(RentalContext context)
    {
        _context = context;
    }

    public Client Client { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var client = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .ThenInclude(r => r.Product)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            return NotFound();
        }

        Client = client;
        return Page();
    }
}
