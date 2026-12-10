# Лабораторна робота №4. ASP.NET Core Razor Pages та Web API

Дисципліна: «Платформи корпоративних інформаційних систем».
Варіант №10 — «Прокат товарів».

Завдання: створити застосунок, який дозволяє відображати, створювати, редагувати та видаляти
інформацію за допомогою ASP.NET Core Razor Pages та Web API, використовуючи предметну область
лабораторної роботи №1. Для роботи з базою даних використано Entity Framework Core.

## Технології

- C#, .NET 10;
- ASP.NET Core Razor Pages — вебінтерфейс;
- ASP.NET Core Web API (контролери з `[ApiController]`) — REST API у форматі JSON;
- Entity Framework Core 10 + SQLite, міграції (`dotnet-ef` 10.0.16), LINQ;
- `Microsoft.AspNetCore.OpenApi` — опис API у форматі OpenAPI 3.1;
- `Swashbuckle.AspNetCore.SwaggerUI` — Swagger UI для перегляду та перевірки API;
- xUnit + `Microsoft.AspNetCore.Mvc.Testing` — інтеграційні тести API.

## Структура проєкту

```
Lab 4/
├── RentalWeb.slnx
├── dotnet-tools.json                 — локальний інструмент dotnet-ef
├── README.md
├── RentalWeb/                        — вебзастосунок (Razor Pages + Web API)
│   ├── Program.cs                    — DI, EF Core, Razor Pages, контролери, OpenAPI, Swagger UI
│   ├── appsettings.json              — рядок підключення RentalDb
│   ├── Models/                       — Client, Product, Rental (валідація), RentalDto (відповідь API)
│   ├── Data/                         — RentalContext (Fluent API), SeedData (тестові дані)
│   ├── Migrations/                   — міграція InitialCreate
│   ├── Services/RentalRules.cs       — перевірки через БД, спільні для сторінок і API
│   ├── Controllers/                  — API: ClientsController, ProductsController, RentalsController
│   ├── Pages/                        — Razor Pages
│   │   ├── Index                     — головна сторінка
│   │   ├── Clients/, Products/, Rentals/  — Index, Details, Create, Edit, Delete
│   │   └── Shared/                   — макет, поля форм, таблиця прокатів
│   └── wwwroot/                      — CSS, JS, Bootstrap, jQuery Validation
└── RentalWeb.Tests/                  — інтеграційні тести API (23 тести)
```

## Модель даних

Структура і тестові дані такі самі, як у лабораторних №1–3:

```
Client 1 ──< Rental >── 1 Product
```

10 клієнтів, 5 товарів, 17 записів прокату; клієнти з ID 1–5 мають по 2–3 прокати.
Дані задані через `HasData` і створюються разом із міграцією. Навігаційні властивості позначені
`[JsonIgnore]`, щоб уникнути циклічних посилань під час серіалізації та підміни пов'язаних даних через API.

## Razor Pages

| Розділ | Index | Details | Create | Edit | Delete |
|---|---|---|---|---|---|
| Клієнти (`/Clients`) | список | дані та історія прокатів | ✓ | ✓ | ✓ (якщо немає прокатів) |
| Товари (`/Products`) | список | дані та хто орендував | ✓ | ✓ | ✓ (якщо немає прокатів) |
| Прокат (`/Rentals`) | усі записи, фільтри `?clientId=`, `?productId=`, `?active=true` | клієнт, товар, дати, сума | ✓ | ✓ | ✓ |

Форми прив'язують лише перелічені поля через `TryUpdateModelAsync` (захист від overposting),
мають antiforgery-захист і валідацію в браузері та на сервері.

## Web API

Базові адреси: `/api/clients`, `/api/products`, `/api/rentals`.

| Метод | Адреса | Відповідь |
|---|---|---|
| GET | `/api/clients` | 200 + список |
| GET | `/api/clients/{id}` | 200 або 404 |
| GET | `/api/clients/{id}/rentals` | 200 + прокати клієнта або 404 |
| POST | `/api/clients` | 201 + `Location` або 400 |
| PUT | `/api/clients/{id}` | 204, 400 або 404 |
| DELETE | `/api/clients/{id}` | 204, 404 або 409 (є записи прокату) |
| OPTIONS | `/api/clients`, `/api/clients/{id}` | 204 + заголовок `Allow` |

Для товарів — те саме (`/api/products`, `/api/products/{id}/rentals`). Для прокатів:
`GET /api/rentals?clientId=&productId=&active=` (фільтри необов'язкові), `GET/PUT/DELETE /api/rentals/{id}`,
`POST /api/rentals`. Відповідь для прокату містить ім'я клієнта, назву товару, кількість діб і суму.

Інші коди відповідей:

- `400 Bad Request` — некоректний JSON, неправильний тип чи дата, помилки валідації, зайнятий товар,
  різні id в адресі та в тілі запиту;
- `405 Method Not Allowed` — метод не підтримується ресурсом (наприклад, PATCH);
- `415 Unsupported Media Type` — тіло POST/PUT не в форматі `application/json`.

### Media types

- Запити POST і PUT приймають лише `application/json` (`[Consumes]`).
- Успішні відповіді — `application/json`.
- Помилки — `application/problem+json` (ProblemDetails, RFC 7807/9457).
- Razor Pages повертають `text/html`, форми надсилаються як `application/x-www-form-urlencoded`.

### OpenAPI і Swagger

- Опис API: <http://localhost:5007/openapi/v1.json> (OpenAPI 3.1).
- Swagger UI: <http://localhost:5007/swagger> — перегляд усіх операцій і виконання запитів.

Приклад запиту з терміналу:

```bash
curl -X POST http://localhost:5007/api/products \
  -H "Content-Type: application/json" \
  -d '{"name":"Електросамокат Xiaomi 4","description":"Запас ходу 35 км","price":15000.50,"dailyRate":300}'
```

## Як застосовано матеріали

| Матеріал | Використання |
|---|---|
| Media type (Wikipedia) | Чіткі типи вмісту: `application/json` для даних, `application/problem+json` для помилок, `text/html` для сторінок; 415 для непідтримуваного типу |
| OPTIONS request method (MDN) | Дія `[HttpOptions]` у кожному контролері повертає 204 і заголовок `Allow` з дозволеними методами |
| Create web APIs with ASP.NET Core | `ControllerBase`, `[ApiController]` (атрибутна маршрутизація, автоматичний 400, ProblemDetails), `CreatedAtAction`, `NotFound`, `ValidationProblem`, `[Consumes]`, `[ProducesResponseType]` |
| OpenAPI Initiative | Опис API у стандарті OpenAPI 3.1 (`/openapi/v1.json`) і Swagger UI на його основі |
| Serialization extensions (HttpClient) | Інтеграційні тести використовують `GetFromJsonAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`, `ReadFromJsonAsync` |

## Запуск на macOS

Потрібен .NET SDK 10.

```bash
cd "Lab 4"
dotnet tool restore
dotnet restore
dotnet build
cd RentalWeb
dotnet run --launch-profile http
```

Відкрити: <http://localhost:5007> (сторінки) і <http://localhost:5007/swagger> (API).

Під час запуску застосунок викликає `Database.Migrate()`: якщо файлу `RentalWeb/rental_web.db` немає,
база створюється з міграції разом із тестовими даними. Щоб повернутися до початкових даних,
зупиніть застосунок і видаліть `rental_web.db`.

Створити базу окремо (з папки `RentalWeb`):

```bash
dotnet dotnet-ef database update
```

## Тести

З папки `Lab 4`:

```bash
dotnet test
```

23 інтеграційні тести запускають застосунок у пам'яті з окремою тимчасовою базою і перевіряють
CRUD через API, коди відповідей (200, 201, 204, 400, 404, 409, 415), заголовок `Allow`,
типи вмісту, документ OpenAPI та відображення Razor-сторінки.
