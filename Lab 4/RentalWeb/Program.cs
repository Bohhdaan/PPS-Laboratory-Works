using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;
using RentalWeb.Data;
using RentalWeb.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RentalContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RentalDb")));
builder.Services.AddScoped<RentalRules>();

builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.Configure<MvcOptions>(options =>
{
    // Українські повідомлення для помилок перетворення типів під час model binding
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"Значення «{value}» некоректне");
    messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне");
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має бути числом");
});

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// Кирилиця в HTML виводиться як є, а не у вигляді &#x...; кодів
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RentalContext>();
    context.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Значення з форм розбираються за культурою en-US: крапка в цінах, дати у форматі РРРР-ММ-ДД
app.UseRequestLocalization("en-US");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

// Опис API у форматі OpenAPI (/openapi/v1.json) і Swagger UI для його перегляду та перевірки (/swagger)
app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Rental API v1"));

app.MapControllers();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Потрібно для інтеграційних тестів (WebApplicationFactory<Program>)
public partial class Program { }
