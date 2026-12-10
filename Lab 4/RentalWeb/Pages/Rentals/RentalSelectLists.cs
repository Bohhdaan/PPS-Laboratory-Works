using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using RentalWeb.Data;
using RentalWeb.Models;

namespace RentalWeb.Pages.Rentals;

// Списки клієнтів і товарів для випадних списків на сторінках Create та Edit
public static class RentalSelectLists
{
    public static async Task FillAsync(ViewDataDictionary viewData, RentalContext context, Rental rental)
    {
        var clients = await context.Clients
            .AsNoTracking()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Select(c => new { c.ClientId, Name = c.LastName + " " + c.FirstName + " " + c.MiddleName })
            .ToListAsync();

        var products = await context.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        viewData["ClientList"] = new SelectList(clients, "ClientId", "Name", rental.ClientId);
        viewData["ProductList"] = new SelectList(products, nameof(Product.ProductId), nameof(Product.Name), rental.ProductId);
    }
}
