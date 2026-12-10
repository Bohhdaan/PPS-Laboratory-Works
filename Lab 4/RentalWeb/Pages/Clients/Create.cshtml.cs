using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Clients;

public class CreateModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public CreateModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Client Client { get; private set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        // Прив'язуються лише перелічені поля форми (захист від overposting)
        var updated = await TryUpdateModelAsync(Client, nameof(Client),
            c => c.LastName, c => c.FirstName, c => c.MiddleName, c => c.PassportSeries,
            c => c.PassportNumber, c => c.City, c => c.StreetAddress, c => c.Phone);

        await _rules.CheckClientAsync(Client, ModelState, nameof(Client));

        if (!updated || !ModelState.IsValid)
        {
            return Page();
        }

        _context.Clients.Add(Client);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Клієнта «{Client.FullName}» додано.";
        return RedirectToPage("Index");
    }
}
