# Лабораторна робота №6. OData

Варіант №10 — «Прокат товарів». Перегляд, створення, редагування та видалення клієнтів, товарів
і записів прокату через спеціалізований вебсервіс OData.

## Технології

C#, .NET 10, ASP.NET Core, OData (`Microsoft.AspNetCore.OData`), Entity Framework Core + SQLite,
вебінтерфейс на HTML/CSS/JavaScript (без сторонніх бібліотек).

## Структура

```
Lab 6/RentalOData/
├── Program.cs           — EF Core, OData (EDM-модель, маршрут /odata), статичні файли
├── Models/              — Client, Product, Rental (атрибути валідації)
├── Data/                — RentalContext, тестові дані (10 клієнтів, 5 товарів, 17 прокатів)
├── Migrations/          — міграція InitialCreate
├── Services/            — RentalRules: унікальність, існування, зайнятість товару
├── Controllers/         — ClientsController, ProductsController, RentalsController (ODataController)
└── wwwroot/             — index.html, app.js, style.css — інтерфейс, який працює через OData
```

## Запуск

```bash
cd "Lab 6"
dotnet tool restore
cd RentalOData
dotnet run --launch-profile http
```

Відкрити: <http://localhost:5049>. База `rental_odata.db` створюється автоматично під час першого запуску.

## OData

| Запит | Що робить |
|---|---|
| `GET /odata/Clients` | список клієнтів |
| `GET /odata/Clients(1)?$expand=Rentals($expand=Product)` | клієнт з історією прокатів |
| `GET /odata/Rentals?$expand=Client,Product&$orderby=IssueDate` | прокати з клієнтами й товарами |
| `GET /odata/Rentals?$filter=ReturnDate eq null` | товари, які зараз у прокаті |
| `GET /odata/Products?$select=Name,DailyRate&$count=true` | вибрані поля та кількість записів |
| `POST /odata/Clients` | створення (201) |
| `PUT /odata/Clients(1)` | редагування (204) |
| `DELETE /odata/Clients(1)` | видалення (204; 409, якщо є прокати) |
| `GET /odata/$metadata` | опис моделі даних |

Те саме доступно для `Products` і `Rentals`. Некоректні дані повертають 400 з описом помилок.
Інтерфейс показує під таблицею останній виконаний OData-запит.
