# Лабораторна робота №1. ADO.NET

Дисципліна: «Платформи корпоративних інформаційних систем».
Варіант №10 — «Прокат товарів».

## Технології

- C#, .NET 10 (консольний застосунок);
- ADO.NET-провайдер `Microsoft.Data.Sqlite` (`SqliteConnection`, `SqliteCommand`, `SqliteParameter`, `SqliteDataReader`, `DataTable`);
- СУБД SQLite (база даних зберігається в одному файлі `rental.db`, окремий сервер не потрібен).

## Структура проєкту

```
lab 1/
├── Database/
│   ├── 01_create_database.sql   — створення (очищення) бази даних
│   ├── 02_create_tables.sql     — таблиці, ключі, обмеження, індекси
│   ├── 03_insert_data.sql       — тестові дані
│   └── 04_check_queries.sql     — контрольні запити
├── RentalApp/
│   ├── RentalApp.csproj
│   ├── appsettings.json         — рядок підключення
│   ├── RentalDatabase.cs        — робота з БД через ADO.NET
│   └── Program.cs               — меню та виведення таблиць
├── .gitignore
└── README.md
```

## Структура бази даних (3НФ)

```
Clients (ClientId PK, LastName, FirstName, MiddleName, PassportSeries, PassportNumber,
         City, StreetAddress, Phone)
Products (ProductId PK, Name, Description, Price, DailyRate)
Rentals (RentalId PK, ClientId FK → Clients, ProductId FK → Products, IssueDate, ReturnDate)

Clients 1 ──< Rentals >── 1 Products
```

- `Price` — вартість товару, `DailyRate` — вартість прокату за добу.
- `ReturnDate = NULL` — товар ще не повернено.
- Кількість діб і сума прокату не зберігаються, а обчислюються в запиті, бо це похідні дані.
- Обмеження: `PRIMARY KEY`, `FOREIGN KEY`, `NOT NULL`, `UNIQUE` (паспорт, телефон, назва товару),
  `CHECK` (непорожні текстові поля, серія паспорта — 2 великі українські літери, номер — 6 цифр,
  телефон `+380XXXXXXXXX`, існуючі календарні дати у форматі `РРРР-ММ-ДД`,
  дата повернення ≥ дати видачі, ціни — числа більші за 0).
- Кожен товар існує в одному екземплярі, тому тригери `TR_Rentals_NoOverlap_*` забороняють
  перетин періодів прокату одного товару.

Наповнення: 10 клієнтів, 5 товарів, 17 записів прокату; клієнти з ID 1–5 мають по 2–3 прокати.

## Як створити базу даних

Варіант 1 — автоматично. Під час першого запуску програма сама створює файл `rental.db`
і виконує скрипти `01`–`03` з папки `Database`.

Варіант 2 — вручну через `sqlite3` (з папки `lab 1/RentalApp`):

```bash
cat ../Database/01_create_database.sql ../Database/02_create_tables.sql ../Database/03_insert_data.sql | sqlite3 rental.db
```

Перевірка наповнення:

```bash
sqlite3 -header -column rental.db < ../Database/04_check_queries.sql
```

Щоб перестворити базу з нуля, достатньо видалити файл `rental.db` і запустити програму знову.

## Як налаштувати підключення

Рядок підключення задається у файлі `RentalApp/appsettings.json`:

```json
{
  "ConnectionString": "Data Source=rental.db;Foreign Keys=True"
}
```

- `Data Source` — шлях до файлу бази (відносний шлях рахується від поточної папки запуску);
- `Foreign Keys=True` — вмикає перевірку зовнішніх ключів у SQLite.

## Як запустити програму

Потрібен .NET SDK 10.

```bash
cd RentalApp
dotnet run
```

Пункти меню:

1. Список клієнтів.
2. Список товарів.
3. Усі записи прокату (клієнт, товар, дати, вартість за добу, кількість діб, сума).
4. Хто орендував вибраний товар (запит з параметром `@productId`).
5. Історія прокатів вибраного клієнта (запит з параметром `@clientId`).
6. Клієнти з двома і більше прокатами (`GROUP BY` + `HAVING`).
0. Вихід.
