using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;
using RentalMvc.Models;

namespace RentalMvc.Controllers;

public class ClientsController : Controller
{
    private readonly RentalContext _context;

    public ClientsController(RentalContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clients = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();

        return View(clients);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .ThenInclude(r => r.Product)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            return NotFound();
        }

        return View(client);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("LastName,FirstName,MiddleName,PassportSeries,PassportNumber,City,StreetAddress,Phone")] Client client)
    {
        await CheckUniqueFieldsAsync(client);

        if (!ModelState.IsValid)
        {
            return View(client);
        }

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Клієнта «{client.FullName}» додано.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        return View(client);
    }

    [HttpPost, ActionName(nameof(Edit))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        // Оновлюються лише перелічені властивості (захист від overposting)
        var updated = await TryUpdateModelAsync(client, "",
            c => c.LastName, c => c.FirstName, c => c.MiddleName, c => c.PassportSeries,
            c => c.PassportNumber, c => c.City, c => c.StreetAddress, c => c.Phone);

        await CheckUniqueFieldsAsync(client);

        if (!updated || !ModelState.IsValid)
        {
            return View(client);
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Дані клієнта «{client.FullName}» збережено.";
        return RedirectToAction(nameof(Details), new { id = client.ClientId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var client = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Rentals)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            return NotFound();
        }

        return View(client);
    }

    [HttpPost, ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Rentals)
            .FirstOrDefaultAsync(c => c.ClientId == id);

        if (client is null)
        {
            return NotFound();
        }

        if (client.Rentals.Count > 0)
        {
            ModelState.AddModelError("", "Клієнта не можна видалити, поки в нього є записи прокату.");
            return View(client);
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Клієнта «{client.FullName}» видалено.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CheckUniqueFieldsAsync(Client client)
    {
        if (await _context.Clients.AnyAsync(c => c.ClientId != client.ClientId
                && c.PassportSeries == client.PassportSeries && c.PassportNumber == client.PassportNumber))
        {
            ModelState.AddModelError(nameof(Client.PassportNumber), "Клієнт з таким паспортом уже існує");
        }

        if (await _context.Clients.AnyAsync(c => c.ClientId != client.ClientId && c.Phone == client.Phone))
        {
            ModelState.AddModelError(nameof(Client.Phone), "Клієнт з таким телефоном уже існує");
        }
    }
}
