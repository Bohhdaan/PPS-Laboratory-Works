using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using RentalOData.Data;
using RentalOData.Models;
using RentalOData.Services;

namespace RentalOData.Controllers;

public class RentalsController : ODataController
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public RentalsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    [EnableQuery]
    public IQueryable<Rental> Get() => _context.Rentals;

    [EnableQuery]
    public SingleResult<Rental> Get([FromRoute] int key) =>
        SingleResult.Create(_context.Rentals.Where(r => r.RentalId == key));

    public async Task<IActionResult> Post([FromBody] Rental rental)
    {
        if (rental is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        rental.RentalId = 0;
        await _rules.CheckRentalAsync(rental, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();
        return Created(rental);
    }

    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] Rental rental)
    {
        if (rental is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!await _context.Rentals.AnyAsync(r => r.RentalId == key))
        {
            return NotFound();
        }

        rental.RentalId = key;
        await _rules.CheckRentalAsync(rental, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Rentals.Update(rental);
        await _context.SaveChangesAsync();
        return Updated(rental);
    }

    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var rental = await _context.Rentals.FindAsync(key);
        if (rental is null)
        {
            return NotFound();
        }

        _context.Rentals.Remove(rental);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
