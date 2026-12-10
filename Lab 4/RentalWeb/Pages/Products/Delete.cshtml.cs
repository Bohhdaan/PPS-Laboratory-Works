using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Products;

public class DeleteModel : PageModel
{
    private readonly RentalContext _context;

    public DeleteModel(RentalContext context)
    {
        _context = context;
    }

    public Product Product { get; private set; } = null!;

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

        if (Product.Rentals.Count > 0)
        {
            ModelState.AddModelError("", "Товар не можна видалити, поки є записи його прокату.");
            return Page();
        }

        _context.Products.Remove(Product);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{Product.Name}» видалено.";
        return RedirectToPage("Index");
    }

    private async Task<bool> LoadAsync(int? id)
    {
        var product = await _context.Products
            .Include(p => p.Rentals)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null)
        {
            return false;
        }

        Product = product;
        return true;
    }
}
