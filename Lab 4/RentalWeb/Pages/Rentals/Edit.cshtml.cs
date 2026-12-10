using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Rentals;

public class EditModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public EditModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Rental Rental { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        Rental = rental;
        await RentalSelectLists.FillAsync(ViewData, _context, Rental);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        Rental = rental;
        var updated = await TryUpdateModelAsync(Rental, nameof(Rental),
            r => r.ClientId, r => r.ProductId, r => r.IssueDate, r => r.ReturnDate);

        if (updated)
        {
            await _rules.CheckRentalAsync(Rental, ModelState, nameof(Rental));
        }

        if (!updated || !ModelState.IsValid)
        {
            await RentalSelectLists.FillAsync(ViewData, _context, Rental);
            return Page();
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{Rental.RentalId} збережено.";
        return RedirectToPage("Details", new { id = Rental.RentalId });
    }
}
