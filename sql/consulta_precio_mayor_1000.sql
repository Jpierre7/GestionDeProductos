-- Creo una tabla Producto primero y luego hago la consulta que es un select from de la tabla producto y 
-- filtro los precios mayor a 1000
CREATE TABLE Products (
  Id INT PRIMARY KEY,
  Name NVARCHAR(100),
  Price DECIMAL(18,2),
  Stock INT
);

SELECT Id, Name, Price, Stock
FROM Products
WHERE Price > 1000;
