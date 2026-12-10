using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalApi.Data;
using RentalApi.Models;
using RentalApi.Services;

namespace RentalApi.Controllers;

[ApiController]
[Route("api/rentals")]
public class RentalsController : ControllerBase
{
    private readonly RentalContext _context;
    private readonly RentalRules _rules;

    public RentalsController(RentalContext context, RentalRules rules)
    {
        _context = context;
        _rules = rules;
    }

    // Необов'язкові фільтри з рядка запиту: /api/rentals?clientId=1&productId=2&active=true&search=намет
    [HttpGet]
    public async Task<ActionResult<List<RentalDto>>> GetAll(int? clientId, int? productId, bool? active, string? search)
    {
        var query = WithRelated();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            query = query.Where(r => r.Client.LastName.Contains(text) || r.Client.FirstName.Contains(text)
                || r.Product.Name.Contains(text));
        }

        if (clientId is not null)
        {
            query = query.Where(r => r.ClientId == clientId);
        }

        if (productId is not null)
        {
            query = query.Where(r => r.ProductId == productId);
        }

        if (active == true)
        {
            query = query.Where(r => r.ReturnDate == null);
        }
        else if (active == false)
        {
            query = query.Where(r => r.ReturnDate != null);
        }

        var rentals = await query.OrderBy(r => r.IssueDate).ThenBy(r => r.RentalId).ToListAsync();
        return rentals.Select(RentalDto.From).ToList();
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RentalDto>> GetById(int id)
    {
        var rental = await WithRelated().FirstOrDefaultAsync(r => r.RentalId == id);
        return rental is null ? NotFound() : RentalDto.From(rental);
    }

    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RentalDto>> Create(Rental rental)
    {
        rental.RentalId = 0;
        await _rules.CheckRentalAsync(rental, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync();

        var created = await WithRelated().FirstAsync(r => r.RentalId == rental.RentalId);
        return CreatedAtAction(nameof(GetById), new { id = rental.RentalId }, RentalDto.From(created));
    }

    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, Rental rental)
    {
        if (rental.RentalId != 0 && rental.RentalId != id)
        {
            ModelState.AddModelError(nameof(Rental.RentalId), "Ідентифікатор в адресі та в тілі запиту не збігаються");
            return ValidationProblem(ModelState);
        }

        var existing = await _context.Rentals.FindAsync(id);
        if (existing is null)
        {
            return NotFound();
        }

        rental.RentalId = id;
        await _rules.CheckRentalAsync(rental, ModelState);
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        _context.Entry(existing).CurrentValues.SetValues(rental);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Повернення товару: проставляє дату повернення (за замовчуванням — сьогодні)
    [HttpPost("{id:int}/return")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RentalDto>> Return(int id, DateOnly? date)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        if (rental.ReturnDate is not null)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Товар за цим прокатом уже повернено.");
        }

        var returnDate = date ?? DateOnly.FromDateTime(DateTime.Today);
        if (returnDate < rental.IssueDate)
        {
            ModelState.AddModelError(nameof(Rental.ReturnDate), "Дата повернення не може бути раніше дати видачі");
            return ValidationProblem(ModelState);
        }

        rental.ReturnDate = returnDate;
        await _context.SaveChangesAsync();

        var updated = await WithRelated().FirstAsync(r => r.RentalId == id);
        return RentalDto.From(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var rental = await _context.Rentals.FindAsync(id);
        if (rental is null)
        {
            return NotFound();
        }

        _context.Rentals.Remove(rental);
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

    private IQueryable<Rental> WithRelated() =>
        _context.Rentals.AsNoTracking().Include(r => r.Client).Include(r => r.Product);
}
