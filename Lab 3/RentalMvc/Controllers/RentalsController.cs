using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;
using RentalMvc.Models;

namespace RentalMvc.Controllers;

public class RentalsController : Controller
{
    private readonly RentalContext _context;

    public RentalsController(RentalContext context)
    {
        _context = context;
    }

    // clientId і productId приходять із рядка запиту, наприклад /Rentals?productId=2
    public async Task<IActionResult> Index(int? clientId, int? productId)
    {
        var query = _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .AsQueryable();

        if (clientId is not null)
        {
            query = query.Where(r => r.ClientId == clientId);
            ViewData["Filter"] = (await _context.Clients.FindAsync(clientId))?.FullName;
        }

        if (productId is not null)
        {
            query = query.Where(r => r.ProductId == productId);
            ViewData["Filter"] = (await _context.Products.FindAsync(productId))?.Name;
        }

        var rentals = await query
            .OrderBy(r => r.IssueDate)
            .ThenBy(r => r.RentalId)
            .ToListAsync();

        return View(rentals);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var rental = await FindWithRelatedAsync(id.Value);
        if (rental is null)
        {
            return NotFound();
        }

        return View(rental);
    }

    public async Task<IActionResult> Create(int? clientId, int? productId)
    {
        var rental = new Rental
        {
            IssueDate = DateOnly.FromDateTime(DateTime.Today),
            ClientId = clientId ?? 0,
            ProductId = productId ?? 0
        };

        await FillSelectListsAsync(rental);
        return View(rental);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ClientId,ProductId,IssueDate,ReturnDate")] Rental rental)
    {
        await CheckRentalAsync(rental);

        if (!ModelState.IsValid)
        {
            await FillSelectListsAsync(rental);
            return View(rental);
        }

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{rental.RentalId} оформлено.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        await FillSelectListsAsync(rental);
        return View(rental);
    }

    [HttpPost, ActionName(nameof(Edit))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        var updated = await TryUpdateModelAsync(rental, "",
            r => r.ClientId, r => r.ProductId, r => r.IssueDate, r => r.ReturnDate);

        await CheckRentalAsync(rental);

        if (!updated || !ModelState.IsValid)
        {
            await FillSelectListsAsync(rental);
            return View(rental);
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{rental.RentalId} збережено.";
        return RedirectToAction(nameof(Details), new { id = rental.RentalId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var rental = await FindWithRelatedAsync(id.Value);
        if (rental is null)
        {
            return NotFound();
        }

        return View(rental);
    }

    [HttpPost, ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        _context.Rentals.Remove(rental);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Прокат №{id} видалено.";
        return RedirectToAction(nameof(Index));
    }

    private Task<Rental?> FindWithRelatedAsync(int id)
    {
        return _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .FirstOrDefaultAsync(r => r.RentalId == id);
    }

    // Перевіряє, що клієнт і товар існують і товар не виданий іншому клієнту на цей період
    private async Task CheckRentalAsync(Rental rental)
    {
        if (rental.ClientId > 0 && !await _context.Clients.AnyAsync(c => c.ClientId == rental.ClientId))
        {
            ModelState.AddModelError(nameof(Rental.ClientId), "Такого клієнта не існує");
        }

        if (rental.ProductId > 0 && !await _context.Products.AnyAsync(p => p.ProductId == rental.ProductId))
        {
            ModelState.AddModelError(nameof(Rental.ProductId), "Такого товару не існує");
            return;
        }

        var end = rental.ReturnDate ?? DateOnly.MaxValue;
        var busy = await _context.Rentals.AnyAsync(r =>
            r.RentalId != rental.RentalId
            && r.ProductId == rental.ProductId
            && r.IssueDate <= end
            && rental.IssueDate <= (r.ReturnDate ?? DateOnly.MaxValue));

        if (busy)
        {
            ModelState.AddModelError(nameof(Rental.ProductId), "Товар уже виданий у прокат на цей період");
        }
    }

    private async Task FillSelectListsAsync(Rental rental)
    {
        var clients = await _context.Clients
            .AsNoTracking()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Select(c => new { c.ClientId, Name = c.LastName + " " + c.FirstName + " " + c.MiddleName })
            .ToListAsync();

        var products = await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        ViewData["ClientId"] = new SelectList(clients, "ClientId", "Name", rental.ClientId);
        ViewData["ProductId"] = new SelectList(products, nameof(Product.ProductId), nameof(Product.Name), rental.ProductId);
    }
}
