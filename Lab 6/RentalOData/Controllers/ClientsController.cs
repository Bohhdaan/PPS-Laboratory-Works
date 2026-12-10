using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using RentalOData.Data;
using RentalOData.Models;
using RentalOData.Services;

namespace RentalOData.Controllers;

public class ClientsController : ODataController
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public ClientsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    [EnableQuery]
    public IQueryable<Client> Get() => _context.Clients;

    [EnableQuery]
    public SingleResult<Client> Get([FromRoute] int key) =>
        SingleResult.Create(_context.Clients.Where(c => c.ClientId == key));

    public async Task<IActionResult> Post([FromBody] Client client)
    {
        if (client is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        client.ClientId = 0;
        await _rules.CheckClientAsync(client, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return Created(client);
    }

    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] Client client)
    {
        if (client is null || !ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (!await _context.Clients.AnyAsync(c => c.ClientId == key))
        {
            return NotFound();
        }

        client.ClientId = key;
        await _rules.CheckClientAsync(client, ModelState);
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Clients.Update(client);
        await _context.SaveChangesAsync();
        return Updated(client);
    }

    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var client = await _context.Clients.FindAsync(key);
        if (client is null)
        {
            return NotFound();
        }

        if (await _rules.ClientHasRentalsAsync(key))
        {
            return Conflict("Клієнта не можна видалити, поки в нього є записи прокату.");
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
