using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using RentalOData.Data;
using RentalOData.Models;
using RentalOData.Services;

namespace RentalOData.Controllers;

public class ProductsController : ODataController
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public ProductsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    [EnableQuery]
    public IQueryable<Product> Get() => _context.Products;

    [EnableQuery]
    public SingleResult<Product> Get([FromRoute] int key) =>
        SingleResult.Create(_context.Products.Where(p => p.ProductId == key));

    public async Task<IActionResult> Post([FromBody] Product product)
    {
        if (product is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        product.ProductId = 0;
        await _rules.CheckProductAsync(product, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return Created(product);
    }

    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] Product product)
    {
        if (product is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!await _context.Products.AnyAsync(p => p.ProductId == key))
        {
            return NotFound();
        }

        product.ProductId = key;
        await _rules.CheckProductAsync(product, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return Updated(product);
    }

    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var product = await _context.Products.FindAsync(key);
        if (product is null)
        {
            return NotFound();
        }

        if (await _rules.ProductHasRentalsAsync(key))
        {
            return Conflict("Товар не можна видалити, поки є записи його прокату.");
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
