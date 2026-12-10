using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalApi.Data;
using RentalApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RentalContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RentalDb")));
builder.Services.AddScoped<RentalRules>();

builder.Services.AddControllers();
builder.Services.Configure<MvcOptions>(options =>
{
    // Українські повідомлення для помилок перетворення типів
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"Значення «{value}» некоректне");
    messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне");
});
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<RentalContext>().Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

// Інтерфейс (wwwroot/index.html + скомпільований TypeScript) і REST API в одному застосунку
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
