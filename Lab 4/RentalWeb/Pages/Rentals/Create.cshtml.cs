using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Rentals;

public class CreateModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public CreateModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Rental Rental { get; private set; } = new();

    public async Task OnGetAsync(int? clientId, int? productId)
    {
        Rental = new Rental
        {
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            ClientId = clientId ?? 0,
            ProductId = productId ?? 0
        };

        await RentalSelectLists.FillAsync(ViewData, _context, Rental);
    }

    public async Task<IActionResult> OnPostAsync()
    {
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

        _context.Rentals.Add(Rental);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{Rental.RentalId} оформлено.";
        return RedirectToPage("Index");
    }
}
