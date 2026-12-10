# Лабораторна робота №7. .NET MAUI

Варіант №10 — «Прокат товарів». Кросплатформений настільний застосунок на .NET MAUI для перегляду,
створення, редагування та видалення клієнтів, товарів і записів прокату.

## Технології

C#, .NET 10, .NET MAUI (Mac Catalyst, Windows), Entity Framework Core + SQLite.

## Можливості

- Вкладки **Клієнти**, **Товари**, **Прокат** (Shell TabBar); пошук у кожному списку,
  фільтр «Лише не повернені» для прокатів.
- Створення, редагування, видалення для всіх трьох сутностей.
- Картка клієнта показує історію прокатів, картка товару — хто його орендував; з картки можна одразу
  оформити прокат для цього клієнта або товару.
- Форма прокату: вибір клієнта й товару, дата видачі, позначка «Товар повернено» з датою повернення,
  попередній розрахунок кількості діб і суми.
- Перевірки: обов'язкові поля, формати паспорта (2 великі українські літери + 6 цифр) і телефону
  (`+380XXXXXXXXX`), ціни більші за 0, дата повернення не раніше дати видачі, унікальність паспорта,
  телефону та назви товару, товар недоступний, якщо він уже в прокаті на вибраний період.
- Клієнта або товар із записами прокату видалити не можна.
- Дані зберігаються в SQLite (`rental_maui.db` у папці даних застосунку) і не зникають після перезапуску.
  Під час першого запуску створюються тестові дані: 10 клієнтів, 5 товарів, 17 записів прокату.

## Структура

```
Lab 7/RentalMaui/
├── MauiProgram.cs        — DI, фабрика DbContext, створення бази
├── App.xaml, AppShell.xaml — стилі, вкладки і маршрути
├── Models/               — Client, Product, Rental (атрибути валідації)
├── Data/                 — RentalContext, тестові дані
├── Services/             — RentalRules (перевірки через базу), ModelValidator, Format
├── Pages/                — списки та форми: Clients, ClientEdit, Products, ProductEdit, Rentals, RentalEdit
├── Platforms/            — MacCatalyst, Windows
└── Resources/            — іконка і заставка
```

## Запуск на MacBook (Apple Silicon)

Потрібні .NET SDK 10, Xcode (з App Store) і workload MAUI:

```bash
sudo xcode-select -s /Applications/Xcode.app
dotnet workload install maui
cd "Lab 7/RentalMaui"
dotnet build -t:Run -f net10.0-maccatalyst
```

## Запуск на Windows

Visual Studio 2026 з навантаженням «.NET Multi-platform App UI development» → відкрити
`RentalMaui.csproj` → ціль `Windows Machine` → Run. Або з терміналу:

```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```
