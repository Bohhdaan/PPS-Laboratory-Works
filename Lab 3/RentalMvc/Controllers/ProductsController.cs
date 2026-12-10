using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;
using RentalMvc.Models;

namespace RentalMvc.Controllers;

public class ProductsController : Controller
{
    private readonly RentalContext _context;

    public ProductsController(RentalContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var products = await _context.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return View(products);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .ThenInclude(r => r.Client)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,DailyRate")] Product product)
    {
        await CheckUniqueNameAsync(product);

        if (!ModelState.IsValid)
        {
            return View(product);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{product.Name}» додано.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName(nameof(Edit))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        var updated = await TryUpdateModelAsync(product, "",
            p => p.Name, p => p.Description, p => p.Price, p => p.DailyRate);

        await CheckUniqueNameAsync(product);

        if (!updated || !ModelState.IsValid)
        {
            return View(product);
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{product.Name}» збережено.";
        return RedirectToAction(nameof(Details), new { id = product.ProductId });
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Rentals)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            return NotFound();
        }

        return View(product);
    }

    [HttpPost, ActionName(nameof(Delete))]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products
            .Include(p => p.Rentals)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            return NotFound();
        }

        if (product.Rentals.Count > 0)
        {
            ModelState.AddModelError("", "Товар не можна видалити, поки є записи його прокату.");
            return View(product);
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{product.Name}» видалено.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CheckUniqueNameAsync(Product product)
    {
        if (await _context.Products.AnyAsync(p => p.ProductId != product.ProductId && p.Name == product.Name))
        {
            ModelState.AddModelError(nameof(Product.Name), "Товар з такою назвою вже існує");
        }
    }
}
