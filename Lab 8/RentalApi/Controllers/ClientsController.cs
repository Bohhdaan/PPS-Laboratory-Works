using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalApi.Data;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public ClientsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    // Пошук за прізвищем, ім'ям, телефоном або номером паспорта: /api/clients?search=Шевч
    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetAll(string? search)
    {
        var query = _context.Clients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(c => c.LastName.Contains(text) || c.FirstName.Contains(text)
                || c.Phone.Contains(text) || c.PassportNumber.Contains(text));
        }

        return await query.OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ToListAsync();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Client>> GetById(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        return client is null ? NotFound() : client;
    }

    [HttpGet("{id:int}/rentals")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<RentalDto>>> GetRentals(int id)
    {
        if (!await _context.Clients.AnyAsync(c => c.ClientId == id))
        {
            return NotFound();
        }

        var rentals = await _context.Rentals
            .AsNoTracking()
            .Include(r => r.Client)
            .Include(r => r.Product)
            .Where(r => r.ClientId == id)
            .OrderBy(r => r.IssueDate)
            .ToListAsync();

        return rentals.Select(RentalDto.From).ToList();
    }

    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Client>> Create(Client client)
    {
        client.ClientId = 0;
        await _rules.CheckClientAsync(client, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = client.ClientId }, client);
    }

    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Client client)
    {
        if (client.ClientId != 0 && client.ClientId != id)
        {
            ModelState.AddModelError(nameof(Client.ClientId), "Ідентифікатор в адресі та в тілі запиту не збігаються");
            return ValidationProblem(ModelState);
        }

        var existing = await _context.Clients.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        client.ClientId = id;
        await _rules.CheckClientAsync(client, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Entry(existing).CurrentValues.SetValues(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client is null)
        {
            return NotFound();
        }

        if (await _rules.ClientHasRentalsAsync(id))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                title: "Клієнта не можна видалити, поки в нього є записи прокату.");
        }

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // OPTIONS повідомляє клієнту, які HTTP-методи підтримує ресурс (заголовок Allow)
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
