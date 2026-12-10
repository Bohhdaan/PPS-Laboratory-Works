-- Створення таблиць бази даних «Прокат товарів» (3НФ).

PRAGMA foreign_keys = ON;

-- Клієнти пункту прокату
CREATE TABLE Clients (
    ClientId        INTEGER PRIMARY KEY AUTOINCREMENT,
    LastName        TEXT    NOT NULL CHECK (length(trim(LastName)) > 0),
    FirstName       TEXT    NOT NULL CHECK (length(trim(FirstName)) > 0),
    MiddleName      TEXT    NOT NULL CHECK (length(trim(MiddleName)) > 0),
    PassportSeries  TEXT    NOT NULL CHECK (PassportSeries GLOB '[АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ][АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ]'),
    PassportNumber  TEXT    NOT NULL CHECK (length(PassportNumber) = 6 AND PassportNumber NOT GLOB '*[^0-9]*'),
    City            TEXT    NOT NULL CHECK (length(trim(City)) > 0),
    StreetAddress   TEXT    NOT NULL CHECK (length(trim(StreetAddress)) > 0),
    Phone           TEXT    NOT NULL UNIQUE CHECK (Phone GLOB '+380[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    CONSTRAINT UQ_Clients_Passport UNIQUE (PassportSeries, PassportNumber)
);

-- Товари, які видаються в прокат
CREATE TABLE Products (
    ProductId    INTEGER PRIMARY KEY AUTOINCREMENT,
    Name         TEXT    NOT NULL UNIQUE CHECK (length(trim(Name)) > 0),
    Description  TEXT    NOT NULL CHECK (length(trim(Description)) > 0),
    Price        NUMERIC NOT NULL CHECK (typeof(Price) IN ('integer', 'real') AND Price > 0),
    DailyRate    NUMERIC NOT NULL CHECK (typeof(DailyRate) IN ('integer', 'real') AND DailyRate > 0)
);

-- Факти прокату: який клієнт, який товар, коли видано і коли повернено
CREATE TABLE Rentals (
    RentalId    INTEGER PRIMARY KEY AUTOINCREMENT,
    ClientId    INTEGER NOT NULL,
    ProductId   INTEGER NOT NULL,
    IssueDate   TEXT    NOT NULL CHECK (date(IssueDate, '+0 days') IS NOT NULL AND IssueDate = date(IssueDate, '+0 days')),
    ReturnDate  TEXT    NULL     CHECK (ReturnDate IS NULL OR (date(ReturnDate, '+0 days') IS NOT NULL AND ReturnDate = date(ReturnDate, '+0 days'))),
    CONSTRAINT FK_Rentals_Clients  FOREIGN KEY (ClientId)  REFERENCES Clients (ClientId)   ON DELETE RESTRICT,
    CONSTRAINT FK_Rentals_Products FOREIGN KEY (ProductId) REFERENCES Products (ProductId) ON DELETE RESTRICT,
    CONSTRAINT CK_Rentals_Dates CHECK (ReturnDate IS NULL OR ReturnDate >= IssueDate)
);

CREATE INDEX IX_Rentals_ClientId  ON Rentals (ClientId);
CREATE INDEX IX_Rentals_ProductId ON Rentals (ProductId);

-- Кожен товар існує в одному екземплярі, тому періоди його прокату не можуть перетинатися.
-- ReturnDate = NULL означає, що товар ще у клієнта (період без кінця).
CREATE TRIGGER TR_Rentals_NoOverlap_Insert
BEFORE INSERT ON Rentals
WHEN EXISTS (
    SELECT 1 FROM Rentals r
    WHERE r.ProductId = NEW.ProductId
      AND r.IssueDate <= COALESCE(NEW.ReturnDate, '9999-12-31')
      AND NEW.IssueDate <= COALESCE(r.ReturnDate, '9999-12-31'))
BEGIN
    SELECT RAISE(ABORT, 'Товар уже видано в прокат на цей період');
END;

CREATE TRIGGER TR_Rentals_NoOverlap_Update
BEFORE UPDATE OF ProductId, IssueDate, ReturnDate ON Rentals
WHEN EXISTS (
    SELECT 1 FROM Rentals r
    WHERE r.ProductId = NEW.ProductId
      AND r.RentalId <> NEW.RentalId
      AND r.IssueDate <= COALESCE(NEW.ReturnDate, '9999-12-31')
      AND NEW.IssueDate <= COALESCE(r.ReturnDate, '9999-12-31'))
BEGIN
    SELECT RAISE(ABORT, 'Товар уже видано в прокат на цей період');
END;
