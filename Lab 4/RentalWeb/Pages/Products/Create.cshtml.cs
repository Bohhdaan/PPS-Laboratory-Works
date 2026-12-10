using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RentalWeb.Data;
using RentalWeb.Models;
using RentalWeb.Services;

namespace RentalWeb.Pages.Products;

public class CreateModel : PageModel
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public CreateModel(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    public Product Product { get; private set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        var updated = await TryUpdateModelAsync(Product, nameof(Product),
            p => p.Name, p => p.Description, p => p.Price, p => p.DailyRate);

        await _rules.CheckProductAsync(Product, ModelState, nameof(Product));

        if (!updated || !ModelState.IsValid)
        {
            return Page();
        }

        _context.Products.Add(Product);
        await _context.SaveChangesAsync();

        TempData["Message"] = $"Товар «{Product.Name}» додано.";
        return RedirectToPage("Index");
    }
}
