using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Products;

public class IndexModel : PageModel
{
    private readonly RentalContext _context;

    public IndexModel(RentalContext context)
    {
        _context = context;
    }

    public List<Product> Products { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
