using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalApi.Data;

namespace RentalApi.Controllers;

public record RegularClient(int ClientId, string FullName, string Phone, int RentalsCount);

public record Stats(int Clients, int Products, int Rentals, int ActiveRentals, decimal Income, List<RegularClient> RegularClients);

// Коротка статистика для головної сторінки
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly RentalContext _context;

    public StatsController(RentalContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<Stats>> Get()
    {
        var returned = await _context.Rentals
            .AsNoTracking()
            .Include(r => r.Product)
            .Where(r => r.ReturnDate != null)
            .ToListAsync();

        var regularClients = await _context.Clients
            .Where(c => c.Rentals.Count >= 2)
            .OrderByDescending(c => c.Rentals.Count)
            .ThenBy(c => c.LastName)
            .Select(c => new RegularClient(c.ClientId, c.LastName + " " + c.FirstName + " " + c.MiddleName,
                c.Phone, c.Rentals.Count))
            .ToListAsync();

        return new Stats(
            await _context.Clients.CountAsync(),
            await _context.Products.CountAsync(),
            await _context.Rentals.CountAsync(),
            await _context.Rentals.CountAsync(r => r.ReturnDate == null),
            returned.Sum(r => r.Cost ?? 0),
            regularClients);
    }
}
