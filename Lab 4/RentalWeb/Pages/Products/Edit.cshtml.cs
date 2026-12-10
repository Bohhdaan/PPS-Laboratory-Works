using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Products;

public class EditModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public EditModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Product Product { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        Product = product;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        Product = product;
        var updated = await TryUpdateModelAsync(Product, nameof(Product),
            p => p.Name, p => p.Description, p => p.Price, p => p.DailyRate);

        await _rules.CheckProductAsync(Product, ModelState, nameof(Product));

        if (!updated || !ModelState.IsValid)
        {
            return Page();
        }

        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{Product.Name}» збережено.";
        return RedirectToPage("Details", new { id = Product.ProductId });
    }
}
