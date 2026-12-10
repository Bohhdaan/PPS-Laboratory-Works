using Microsoft.EntityFrameworkCore;
using RentalMvc.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RentalContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("RentalDb")));

builder.Services.AddControllersWithViews(options =>
{
    // Українські повідомлення для помилок перетворення типів під час model binding
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Поле обов'язкове");
    messages.SetAttemptedValueIsInvalidAccessor((value, _) => $"Значення «{value}» некоректне");
    messages.SetValueIsInvalidAccessor(value => $"Значення «{value}» некоректне");
    messages.SetValueMustBeANumberAccessor(field => $"Поле «{field}» має бути числом");
    messages.SetMissingBindRequiredValueAccessor(field => $"Не передано значення поля «{field}»");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RentalContext>();
    context.Database.Migrate();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Значення з форм розбираються за культурою en-US: крапка в цінах, дати у форматі РРРР-ММ-ДД
app.UseRequestLocalization("en-US");

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
