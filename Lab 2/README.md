# Лабораторна робота №2. Entity Framework Core

Дисципліна: «Платформи корпоративних інформаційних систем».
Варіант №10 — «Прокат товарів».

Завдання: створити застосунок, який за допомогою Entity Framework Core відображає інформацію
з предметної області лабораторної роботи №1.

## Технології

- C#, .NET 10, консольний застосунок;
- Entity Framework Core 10 (`Microsoft.EntityFrameworkCore.Sqlite` 10.0.16);
- провайдер бази даних SQLite (база — один файл `rental_ef.db`, сервер не потрібен);
- міграції EF Core (`Microsoft.EntityFrameworkCore.Design` + локальний інструмент `dotnet-ef`).

## Структура проєкту

```
Lab 2/
├── dotnet-tools.json                 — локальний інструмент dotnet-ef 10.0.16
├── .gitignore
├── README.md
└── RentalAppEF/
    ├── RentalAppEF.csproj
    ├── appsettings.json              — рядок підключення
    ├── Program.cs                    — меню, LINQ-запити, виведення таблиць
    ├── Entities/
    │   ├── Client.cs                 — клієнт
    │   ├── Product.cs                — товар
    │   └── Rental.cs                 — запис прокату
    ├── Data/
    │   ├── RentalContext.cs          — DbContext і конфігурація моделі (Fluent API)
    │   └── SeedData.cs               — початкові дані (HasData)
    └── Migrations/
        ├── 20261210134107_InitialCreate.cs
        ├── 20261210134107_InitialCreate.Designer.cs
        └── RentalContextModelSnapshot.cs
```

## Модель даних

```
Client 1 ──< Rental >── 1 Product
```

| Сутність | Властивості | Навігації |
|---|---|---|
| `Client` | `ClientId` (PK), `LastName`, `FirstName`, `MiddleName`, `PassportSeries`, `PassportNumber`, `City`, `StreetAddress`, `Phone` | `Rentals` |
| `Product` | `ProductId` (PK), `Name`, `Description`, `Price`, `DailyRate` | `Rentals` |
| `Rental` | `RentalId` (PK), `ClientId` (FK), `ProductId` (FK), `IssueDate`, `ReturnDate` | `Client`, `Product` |

- Структура таблиць і тестові дані такі самі, як у лабораторній №1: 10 клієнтів, 5 товарів, 17 прокатів;
  клієнти з ID 1–5 мають по 2–3 прокати.
- `ReturnDate = null` — товар ще не повернено.
- `Rental.Days` і `Rental.Cost` обчислюються в C# і не зберігаються в базі (властивості лише для читання
  EF Core не відображає на стовпці).
- Конфігурація у `OnModelCreating` (Fluent API): обов'язкові поля й довжини, зв'язки
  `HasOne/WithMany/HasForeignKey` з `DeleteBehavior.Restrict`, унікальні індекси (паспорт, телефон,
  назва товару), CHECK-обмеження (формат паспорта й телефону, ціни > 0, дата повернення ≥ дати видачі).

## Як застосовано матеріали EF Core

| Матеріал | Що використано в проєкті |
|---|---|
| Overview of EF Core | Модель = класи сутностей + `DbContext`; база створюється міграціями; читання через LINQ |
| DbContext Lifetime | Контекст живе одну «одиницю роботи»: для кожного пункту меню `using var context = new RentalContext()`; налаштування в `OnConfiguring` |
| Creating and Configuring a Model | Конвенції + Fluent API в `OnModelCreating` (ключі, зв'язки, індекси, обмеження) |
| Querying Data | LINQ: `Where`, `OrderBy`, `Include`, `ThenInclude`, `Select`, `Count`, `FirstOrDefault` |
| Saving Data | Пункт 7: зміна відстежуваної сутності + `SaveChanges()` |
| Change Tracking | Пункт 7 виводить стан сутності: `Unchanged` → `Modified` → `Unchanged`; запити лише для читання — з `AsNoTracking()` |
| Database Providers | Провайдер `Microsoft.EntityFrameworkCore.Sqlite` тієї ж мажорної версії (10), що й EF Core; `UseSqlite(...)` |

## Запуск на macOS

Потрібен .NET SDK 10 (`dotnet --list-sdks`).

```bash
cd "Lab 2"
dotnet tool restore
cd RentalAppEF
dotnet run
```

Під час запуску програма викликає `context.Database.Migrate()`: якщо бази немає, вона створюється
з міграції разом із тестовими даними; якщо база вже є, застосовуються лише нові міграції.

Створити базу окремо, без запуску програми:

```bash
dotnet dotnet-ef database update
```

Перестворити базу з нуля: видалити файл `RentalAppEF/rental_ef.db` і запустити програму знову.

## Підключення

Рядок підключення задається у файлі `RentalAppEF/appsettings.json`:

```json
{
  "ConnectionString": "Data Source=rental_ef.db"
}
```

Відносний шлях рахується від папки, з якої запускається програма (для `dotnet run` — `RentalAppEF/`).

## Пункти меню

1. Список клієнтів.
2. Список товарів.
3. Усі записи прокату (клієнт, товар, дати, вартість за добу, кількість діб, сума).
4. Хто орендував вибраний товар.
5. Історія прокатів вибраного клієнта.
6. Клієнти з двома і більше прокатами.
7. Оформити повернення товару (запис зміни в базу через `SaveChanges`).
0. Вихід.

Пункти 1–6 повторюють лабораторну №1 і дають такі самі результати. Пункт 7 змінює дані
(проставляє сьогоднішню дату повернення), тому після нього результати відрізнятимуться
від початкових, доки базу не буде перестворено.

## Робота з міграціями

Міграцію `InitialCreate` створено командою:

```bash
dotnet dotnet-ef migrations add InitialCreate
```

Якщо змінити модель, потрібно додати нову міграцію і застосувати її:

```bash
dotnet dotnet-ef migrations add НазваЗміни
dotnet dotnet-ef database update
```
