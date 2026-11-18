# SQL Server Seed Data

Use the following query to insert 150,000 products into the `Products` table:

```sql
USE OrderDb;
GO

DECLARE @i INT = 1;

WHILE @i <= 150000
BEGIN
    INSERT INTO dbo.Products (Name, Price)
    VALUES (
        CONCAT('Product ', @i),
        CAST(10 + (@i * 2.50) AS DECIMAL(18, 2))
    );

    SET @i = @i + 1;
END;
GO

SELECT * FROM dbo.Products;
```

To delete all product data while keeping the table:

```sql
USE OrderDb;
GO

DELETE FROM dbo.Products;
GO
```
