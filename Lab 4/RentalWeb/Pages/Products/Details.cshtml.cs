using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Products;

public class DetailsModel : PageModel
{
    private readonly RentalContext _context;

    public DetailsModel(RentalContext context)
    {
        _context = context;
    }

    public Product Product { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            return NotFound();
        }

        Product = product;
        return Page();
    }
}
