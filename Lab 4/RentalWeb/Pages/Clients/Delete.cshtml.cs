using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Clients;

public class DeleteModel : PageModel
{
    private readonly RentalContext _context;

    public DeleteModel(RentalContext context)
    {
        _context = context;
    }

    public Client Client { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        return await LoadAsync(id) ? Page() : NotFound();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (!await LoadAsync(id))
        {
            return NotFound();
        }

        if (Client.Rentals.Count > 0)
        {
            ModelState.AddModelError("", "Клієнта не можна видалити, поки в нього є записи прокату.");
            return Page();
        }

        _context.Clients.Remove(Client);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Клієнта «{Client.FullName}» видалено.";
        return RedirectToPage("Index");
    }

    private async Task<bool> LoadAsync(int? id)
    {
        var client = await _context.Clients
            .Include(c => c.Rentals)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            return false;
        }

        Client = client;
        return true;
    }
}
