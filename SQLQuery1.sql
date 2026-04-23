CREATE TABLE Products 
(
	ProductID INT PRIMARY KEY IDENTITY(1,1),
	ProductName VARCHAR(100), 	
	Category VARCHAR(50),
	QuantityPerUnit INT,
	Price DECIMAL(10, 2),
	);