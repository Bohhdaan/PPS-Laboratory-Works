using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalApi.Data;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public ProductsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    // Пошук за назвою або описом: /api/products?search=намет
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAll(string? search)
    {
        var query = _context.Products.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(p => p.Name.Contains(text) || p.Description.Contains(text));
        }

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);
        return product is null ? NotFound() : product;
    }

    [HttpGet("{id:int}/rentals")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RentalDto>>> GetRentals(int id)
    {
        if (!await _context.Products.AnyAsync(p => p.ProductId == id))
        {
            return NotFound();
        }

        var rentals = await _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.ProductId == id)
            .OrderBy(r => r.IssueDate)
            .ToListAsync();

        return rentals.Select(RentalDto.From).ToList();
    }

    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Product>> Create(Product product)
    {
        product.ProductId = 0;
        await _rules.CheckProductAsync(product, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, product);
    }

    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (product.ProductId != 0 && product.ProductId != id)
        {
            ModelState.AddModelError(nameof(Product.ProductId), "Ідентифікатор в адресі та в тілі запиту не збігаються");
            return ValidationProblem(ModelState);
        }

        var existing = await _context.Products.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        product.ProductId = id;
        await _rules.CheckProductAsync(product, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Entry(existing).CurrentValues.SetValues(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        if (await _rules.ProductHasRentalsAsync(id))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                title: "Товар не можна видалити, поки є записи його прокату.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpOptions]
    public IActionResult Options()
    {
        Response.Headers.Allow = "GET, POST, OPTIONS";
        return NoContent();
    }

    [HttpOptions("{id:int}")]
    public IActionResult OptionsById(int id)
    {
        Response.Headers.Allow = "GET, PUT, DELETE, OPTIONS";
        return NoContent();
    }
}
