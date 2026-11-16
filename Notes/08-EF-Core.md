# Entity Framework Core

Entity Framework Core (EF Core) is an object-relational mapper (ORM) for
.NET. It maps C# objects to relational database tables and translates LINQ
queries into SQL.

## What EF Core provides

- Write database queries with strongly typed C# and LINQ.
- Map domain models to database tables and columns.
- Track changes to entities loaded by the current `DbContext`.
- Persist inserts, updates, and deletes when `SaveChanges()` or
  `SaveChangesAsync()` is called.
- Avoid writing most database-specific SQL by hand.

EF Core does not persist changes immediately. It tracks changes in memory until
the application explicitly saves them.

## `DbContext`

`DbContext` is the application's gateway to the database. It manages the
database connection, translates queries, tracks entities, and coordinates
database writes.

In this project, [`AppDbContext`](../OrdersAPI/Data/AppDbContext.cs) exposes
the application's entity sets:

```csharp
public class AppDbContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
}
```

The context is registered in `Program.cs` with SQL Server and the connection
string from `appsettings.json`.

## `DbSet`

Each `DbSet<TEntity>` represents a queryable collection of an entity type.
EF Core normally maps each set to a corresponding database table:

- `DbSet<Order> Orders` maps to the `Orders` table.
- `DbSet<Product> Products` maps to the `Products` table.
- `DbSet<OrderItem> OrderItems` maps to the `OrderItems` table.

`DbSet` supports querying and common write operations:

```csharp
var orders = await dbContext.Orders
    .Where(order => order.TotalPrice > 100)
    .ToListAsync();

dbContext.Orders.Add(order);
await dbContext.SaveChangesAsync();
```

## Typical application flow

```text
Controller -> Service -> AppDbContext -> SQL Server
```

Controllers should delegate business logic to services. Services use
`AppDbContext` to query and persist data, while EF Core translates those
operations into SQL.

## Current project status

`AppDbContext` and its `DbSet` properties are configured, but the current
`OrderService` still stores orders and products in static in-memory lists.
Those lists are not persisted to SQL Server and are lost when the application
restarts. To use EF Core for the order workflow, inject `AppDbContext` into
the service and replace the in-memory list operations with `DbSet` queries and
`SaveChangesAsync()` calls.

## Migrations: Version Control for Your Database

- Track schema changes over time.
- Apply changes incrementally.
- Keep the database aligned with the code.
- Support controller evolution.
