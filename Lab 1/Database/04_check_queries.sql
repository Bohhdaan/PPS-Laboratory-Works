-- Контрольні запити для перевірки наповнення бази даних.

SELECT COUNT(*) AS ClientsCount  FROM Clients;
SELECT COUNT(*) AS ProductsCount FROM Products;

-- Клієнти, які користувалися прокатом не менше двох разів
SELECT c.ClientId, c.LastName, c.FirstName, COUNT(r.RentalId) AS RentalsCount
FROM Clients c
JOIN Rentals r ON r.ClientId = c.ClientId
GROUP BY c.ClientId, c.LastName, c.FirstName
HAVING COUNT(r.RentalId) >= 2
ORDER BY RentalsCount DESC, c.LastName;

-- Перевірка зовнішніх ключів (порожній результат = помилок немає)
PRAGMA foreign_key_check;
