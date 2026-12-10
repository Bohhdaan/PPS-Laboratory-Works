using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.ModelBuilder;
using RentalOData.Data;
using RentalOData.Models;
using RentalOData.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RentalContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RentalDb")));
builder.Services.AddScoped<RentalRules>();

// OData-сервіс за адресою /odata з підтримкою $select, $filter, $orderby, $expand, $count, $top
builder.Services.AddControllers().AddOData(options => options
    .Select().Filter().OrderBy().Expand().Count().SetMaxTop(100)
    .AddRouteComponents("odata", GetEdmModel()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<RentalContext>().Database.Migrate();
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();

// Модель даних (EDM), яку OData описує в /odata/$metadata
static Microsoft.OData.Edm.IEdmModel GetEdmModel()
{
    var model = new ODataConventionModelBuilder();

    model.EntitySet<Client>("Clients").EntityType.Ignore(c => c.FullName);
    model.EntityType<Client>().Ignore(c => c.Passport);
    model.EntitySet<Product>("Products");
    model.EntitySet<Rental>("Rentals").EntityType.Ignore(r => r.Days);
    model.EntityType<Rental>().Ignore(r => r.Cost);

    return model.GetEdmModel();
}
