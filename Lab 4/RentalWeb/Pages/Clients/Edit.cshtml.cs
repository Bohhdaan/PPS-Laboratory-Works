using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Clients;

public class EditModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public EditModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Client Client { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        Client = client;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        Client = client;
        var updated = await TryUpdateModelAsync(Client, nameof(Client),
            c => c.LastName, c => c.FirstName, c => c.MiddleName, c => c.PassportSeries,
            c => c.PassportNumber, c => c.City, c => c.StreetAddress, c => c.Phone);

        await _rules.CheckClientAsync(Client, ModelState, nameof(Client));

        if (!updated || !ModelState.IsValid)
        {
            return Page();
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Дані клієнта «{Client.FullName}» збережено.";
        return RedirectToPage("Details", new { id = Client.ClientId });
    }
}
