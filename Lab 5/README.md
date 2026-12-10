# Лабораторна робота №5. Blazor

Дисципліна: «Платформи корпоративних інформаційних систем».
Варіант №10 — «Прокат товарів».

Завдання: створити застосунок, який дозволяє відображати, створювати, редагувати та видаляти
інформацію за допомогою Blazor, використовуючи предметну область лабораторної роботи №1.
Для роботи з базою даних використано Entity Framework Core.

## Технології

- C#, .NET 10;
- Blazor Web App з інтерактивним серверним рендерингом (`InteractiveServer`, модель Blazor Server);
- Razor-компоненти, `EditForm`, `DataAnnotationsValidator`, `InputText`, `InputNumber`, `InputDate`, `InputSelect`;
- Entity Framework Core 10 + SQLite, `IDbContextFactory`, міграції (`dotnet-ef` 10.0.16);
- Bootstrap 5 (входить у шаблон);
- xUnit + `Microsoft.AspNetCore.Mvc.Testing` — тести.

### Чому Blazor Server

Компоненти виконуються на сервері, а браузер отримує оновлення інтерфейсу через SignalR. Тому компоненти
працюють з базою даних напряму через EF Core, без окремого Web API, і застосунок швидко завантажується.
Blazor WebAssembly потребував би окремого API для доступу до бази, а Blazor Hybrid — нативного
застосунку (.NET MAUI, WPF, WinForms), що не потрібно для цього завдання.

Компонент Blazor Server живе довго (поки відкрита вкладка), тому для кожної операції з базою
створюється окремий короткоживучий `DbContext` через `IDbContextFactory`.

## Структура проєкту

```
Lab 5/
├── RentalBlazor.slnx
├── dotnet-tools.json                     — локальний інструмент dotnet-ef
├── README.md
├── RentalBlazor/                         — вебзастосунок Blazor
│   ├── Program.cs                        — фабрика DbContext, Razor-компоненти, міграції під час запуску
│   ├── appsettings.json                  — рядок підключення RentalDb
│   ├── Models/                           — Client, Product, Rental (атрибути валідації)
│   ├── Data/                             — RentalContext (Fluent API), SeedData (тестові дані)
│   ├── Migrations/                       — міграція InitialCreate
│   ├── Services/
│   │   ├── RentalRules.cs                — перевірки через базу: унікальність, існування, зайнятість товару
│   │   └── Format.cs                     — форматування грошей і дат
│   └── Components/
│       ├── App.razor, Routes.razor       — корінь застосунку і маршрутизація
│       ├── Layout/                       — макет і бокове меню
│       ├── Shared/                       — ModelForm (форма з валідацією), поля форм, таблиця прокатів
│       └── Pages/
│           ├── Home.razor                — головна сторінка
│           ├── Clients/                  — Index, Details, Create, Edit, Delete
│           ├── Products/                 — Index, Details, Create, Edit, Delete
│           └── Rentals/                  — Index, Details, Create, Edit, Delete
└── RentalBlazor.Tests/                   — тести (35)
```

## Модель даних

Структура і тестові дані такі самі, як у лабораторних №1–4:

```
Client 1 ──< Rental >── 1 Product
```

10 клієнтів, 5 товарів, 17 записів прокату; клієнти з ID 1–5 мають по 2–3 прокати.
Дані задані через `HasData` і створюються разом із міграцією. Зв'язки мають `DeleteBehavior.Restrict`.

## Сторінки

| Адреса | Що робить |
|---|---|
| `/` | Кількість клієнтів, товарів, прокатів, активних прокатів; клієнти з 2+ прокатами |
| `/clients`, `/products`, `/rentals` | Списки записів |
| `/clients/{id}` | Дані клієнта та історія його прокатів |
| `/products/{id}` | Дані товару та хто його орендував |
| `/rentals/{id}` | Клієнт, товар, дати, кількість діб і сума |
| `.../create`, `.../{id}/edit` | Форми створення та редагування |
| `.../{id}/delete` | Підтвердження видалення |
| `/rentals?active=true` | Товари, які зараз у прокаті |
| `/rentals/create?clientId=1` | Новий прокат для вибраного клієнта (кнопка на картці клієнта або товару) |

## Валідація

- Атрибути в моделях (`Required`, `StringLength`, `RegularExpression`, `Range`) перевіряє
  `DataAnnotationsValidator` відразу під час введення: серія паспорта — 2 великі українські літери,
  номер — 6 цифр, телефон `+380XXXXXXXXX`, ціни більші за 0, клієнт і товар мають бути обрані.
- `IValidatableObject` у `Rental`: дата повернення не раніше дати видачі.
- Перед збереженням компонент `ModelForm` викликає `RentalRules` і показує помилки під відповідними
  полями через `ValidationMessageStore`: паспорт, телефон чи назва товару вже існують; товар уже
  виданий у прокат на цей період.
- Клієнта або товар, які мають записи прокату, видалити не можна (сторінка видалення показує
  попередження, і перевірка повторюється перед видаленням).

## Запуск на macOS

Потрібен .NET SDK 10.

```bash
cd "Lab 5"
dotnet tool restore
dotnet restore
dotnet build
cd RentalBlazor
dotnet run --launch-profile http
```

Відкрити в браузері: <http://localhost:5160>

Під час запуску застосунок викликає `Database.Migrate()`: якщо файлу `RentalBlazor/rental_blazor.db` немає,
база створюється з міграції разом із тестовими даними. Щоб повернутися до початкових даних,
зупиніть застосунок і видаліть `rental_blazor.db`.

Створити базу окремо (з папки `RentalBlazor`):

```bash
dotnet dotnet-ef database update
```

## Тести

З папки `Lab 5`:

```bash
dotnet test
```

35 тестів:

- `RentalRulesTests` — тестові дані в базі, унікальність паспорта, телефону і назви, перетин періодів прокату;
- `ModelValidationTests` — атрибути валідації моделей, які використовують форми;
- `PagesTests` — застосунок запускається в пам'яті з окремою базою; перевіряється, що всі сторінки
  відкриваються, показують тестові дані, а неіснуючий запис дає 404.
