using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;
using RentalMvc.Models;

namespace RentalMvc.Controllers;

public class HomeController : Controller
{
    private readonly RentalContext _context;

    public HomeController(RentalContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            ClientsCount = await _context.Clients.CountAsync(),
            ProductsCount = await _context.Products.CountAsync(),
            RentalsCount = await _context.Rentals.CountAsync(),
            ActiveRentalsCount = await _context.Rentals.CountAsync(r => r.ReturnDate == null),
            RegularClients = await _context.Clients
                .Where(c => c.Rentals.Count >= 2)
                .OrderByDescending(c => c.Rentals.Count)
                .ThenBy(c => c.LastName)
                .Select(c => new RegularClient
                {
                    ClientId = c.ClientId,
                    FullName = c.LastName + " " + c.FirstName + " " + c.MiddleName,
                    Phone = c.Phone,
                    RentalsCount = c.Rentals.Count
                })
                .ToListAsync()
        };

        return View(model);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
