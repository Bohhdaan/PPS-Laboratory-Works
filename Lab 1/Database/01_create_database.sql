-- Створення (перестворення) бази даних «Прокат товарів».
-- У SQLite база даних — це файл (rental.db), який створюється автоматично під час першого підключення.
-- Скрипт очищує базу від попередніх таблиць, щоб її можна було створити заново.

PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Rentals;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Clients;
