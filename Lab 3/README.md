# Лабораторна робота №3. ASP.NET Core MVC

Дисципліна: «Платформи корпоративних інформаційних систем».
Варіант №10 — «Прокат товарів».

Завдання: створити вебзастосунок на ASP.NET Core MVC, який дозволяє переглядати, створювати,
редагувати та видаляти інформацію предметної області лабораторної роботи №1.
Для роботи з базою даних використано Entity Framework Core.

## Технології

- C#, .NET 10;
- ASP.NET Core MVC (контролери, Razor Views, Tag Helpers, валідація моделей);
- Entity Framework Core 10 + SQLite (`Microsoft.EntityFrameworkCore.Sqlite` 10.0.16);
- міграції EF Core (локальний інструмент `dotnet-ef` 10.0.16);
- Bootstrap 5, jQuery Validation (входять у шаблон MVC);
- xUnit — юніт-тести логіки контролерів.

## Структура проєкту

```
Lab 3/
├── RentalMvc.slnx                    — рішення (вебзастосунок + тести)
├── dotnet-tools.json                 — локальний інструмент dotnet-ef
├── README.md
├── RentalMvc/                        — вебзастосунок
│   ├── Program.cs                    — DI, EF Core, маршрутизація, застосування міграцій
│   ├── appsettings.json              — рядок підключення RentalDb
│   ├── Models/                       — Client, Product, Rental (+ атрибути валідації), HomeViewModel
│   ├── Data/                         — RentalContext (Fluent API), SeedData (тестові дані)
│   ├── Migrations/                   — міграція InitialCreate
│   ├── Controllers/                  — Home, Clients, Products, Rentals
│   ├── Views/                        — Razor-представлення для кожного контролера
│   │   └── Shared/                   — _Layout (навігація), _RentalsTable (спільна таблиця прокатів)
│   └── wwwroot/                      — CSS, JS, бібліотеки Bootstrap і jQuery
└── RentalMvc.Tests/                  — юніт-тести контролерів (xUnit, SQLite у пам'яті)
```

## Модель даних

Структура така сама, як у лабораторних №1 і №2:

```
Client 1 ──< Rental >── 1 Product
```

- **Client** — ПІБ, серія і номер паспорта, місто, адреса, телефон.
- **Product** — назва, опис, вартість товару, вартість прокату за добу.
- **Rental** — клієнт, товар, дата видачі, дата повернення (`null` — товар ще не повернено).
  Кількість діб і сума обчислюються, у базі не зберігаються.

Тестові дані: 10 клієнтів, 5 товарів, 17 записів прокату (клієнти з ID 1–5 мають по 2–3 прокати).
Вони задані через `HasData` і потрапляють у базу разом із міграцією.

## Можливості

| Розділ | Index | Details | Create | Edit | Delete |
|---|---|---|---|---|---|
| Клієнти | список із кількістю прокатів | дані клієнта та історія його прокатів | ✓ | ✓ | ✓ (якщо немає прокатів) |
| Товари | список із кількістю прокатів | дані товару та хто його орендував | ✓ | ✓ | ✓ (якщо немає прокатів) |
| Прокат | усі записи, фільтр `?clientId=` / `?productId=` | клієнт, товар, дати, сума | ✓ | ✓ | ✓ |

Головна сторінка показує кількість клієнтів, товарів, записів прокату, активних прокатів і
список клієнтів із двома і більше прокатами.

### Валідація

- Атрибути `Required`, `StringLength`, `RegularExpression`, `Range` у моделях: обов'язкові поля,
  серія паспорта — 2 великі українські літери, номер — 6 цифр, телефон `+380XXXXXXXXX`, ціни > 0.
- `IValidatableObject` у `Rental`: дата повернення не раніше дати видачі.
- Перевірки в контролерах через базу: унікальність паспорта, телефону, назви товару; існування
  клієнта і товару; товар не можна видати, якщо він уже в прокаті на цей період.
- Клієнта або товар, які мають записи прокату, видалити не можна.
- Валідація працює і в браузері (jQuery Validation), і на сервері (`ModelState.IsValid`).
- Усі POST-форми захищені `[ValidateAntiForgeryToken]`.

## Як застосовано матеріали

| Матеріал | Використання в проєкті |
|---|---|
| Overview of ASP.NET Core MVC | Поділ на Models / Views / Controllers, маршрут `{controller=Home}/{action=Index}/{id?}`, валідація через атрибути, DI контексту в контролери, Razor і Tag Helpers, строго типізовані представлення |
| Handle requests with controllers | Контролери в папці `Controllers`, успадковані від `Controller`; дії повертають `View`, `RedirectToAction`, `NotFound`; залежність (`RentalContext`) передається через конструктор |
| Model Binding | `id` з маршруту, `clientId`/`productId` з рядка запиту, моделі з полів форми; `[Bind]` у Create і `TryUpdateModelAsync` в Edit для захисту від overposting; перевірка `ModelState.IsValid`; українські повідомлення для помилок перетворення типів |
| Test controller logic | Проєкт `RentalMvc.Tests`: тести перевіряють результат дії (`ViewResult`, `RedirectToActionResult`, `NotFoundResult`) і поведінку при невалідному `ModelState` |

Значення з форм розбираються з урахуванням культури, тому застосунок використовує культуру `en-US`:
ціни вводяться з крапкою, дати передаються у форматі `РРРР-ММ-ДД` (поле `type="date"`).

## Запуск на macOS

Потрібен .NET SDK 10.

```bash
cd "Lab 3"
dotnet tool restore
dotnet restore
dotnet build
cd RentalMvc
dotnet run --launch-profile http
```

Відкрити в браузері: <http://localhost:5055>

Під час запуску застосунок викликає `Database.Migrate()`: якщо файлу `RentalMvc/rental_mvc.db`
немає, база створюється з міграції разом із тестовими даними. Щоб повернутися до початкових даних,
зупиніть застосунок і видаліть `rental_mvc.db`.

Створити базу окремо (з папки `RentalMvc`):

```bash
dotnet dotnet-ef database update
```

## Тести

З папки `Lab 3`:

```bash
dotnet test
```

20 тестів перевіряють дії контролерів Clients, Products і Rentals на базі SQLite у пам'яті з тими
самими тестовими даними.

## Підключення до бази

Файл `RentalMvc/appsettings.json`:

```json
"ConnectionStrings": {
  "RentalDb": "Data Source=rental_mvc.db"
}
```
