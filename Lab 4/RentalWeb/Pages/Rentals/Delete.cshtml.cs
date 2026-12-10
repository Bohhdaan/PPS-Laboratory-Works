using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Rentals;

public class DeleteModel : PageModel
{
    private readonly RentalContext _context;

    public DeleteModel(RentalContext context)
    {
        _context = context;
    }

    public Rental Rental { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var rental = await _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.RentalId == id);

        if (rental is null)
        {
            return NotFound();
        }

        Rental = rental;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        _context.Rentals.Remove(rental);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{rental.RentalId} видалено.";
        return RedirectToPage("Index");
    }
}
