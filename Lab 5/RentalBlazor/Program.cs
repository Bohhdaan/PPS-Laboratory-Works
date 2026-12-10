using Microsoft.EntityFrameworkCore;
using RentalBlazor.Components;
using RentalBlazor.Data;
using RentalBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// У Blazor Server компонент живе довго, тому для кожної операції створюється окремий DbContext через фабрику
builder.Services.AddDbContextFactory<RentalContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RentalDb")));
builder.Services.AddScoped<RentalRules>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

using (var context = app.Services.GetRequiredService<IDbContextFactory<RentalContext>>().CreateDbContext())
{
    context.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

// Потрібно для інтеграційних тестів (WebApplicationFactory<Program>)
public partial class Program { }
