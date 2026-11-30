-- Sample query for QueryLens
SELECT *
FROM dbo.Orders
WHERE YEAR(OrderDate) = 2025
  AND CustomerName LIKE '%akbari'
  OR Status NOT IN ('Cancelled', 'Draft');

UPDATE dbo.Customers
SET IsActive = 0;

DELETE FROM dbo.TempOrders;
