# Performance: Async I/O, N+1 Queries, and Caching

## Asynchronous order operations

The order service now uses EF Core's asynchronous database APIs, and its contract returns `Task`-based results. Reads use methods such as `ToListAsync` and `FirstOrDefaultAsync`; writes use `SaveChangesAsync`. The order controllers are `async` and `await` the service calls, so the asynchronous operation is carried all the way from the HTTP request to the database.

Database access is I/O-bound: while the database is working, asynchronous calls let the server release the request thread rather than block it. This improves the server's ability to handle concurrent requests; it does not make an individual database query inherently faster. Use EF Core's async APIs for database I/O rather than wrapping synchronous database calls in `Task.Run`.

## Fixing the N+1 product lookup

Order creation and updates need product prices to calculate the order total. Previously, the service looked up a product separately inside the loop for every requested item. For _N_ items, this could issue _N_ product queries in addition to the other database operations—the N+1 query problem. The repeated database round trips add latency and put unnecessary load on the database.

The current implementation collects the requested product IDs and retrieves matching products in one query:

```csharp
var productIds = request.Items.Select(item => item.ProductId).ToList();
var products = await _context.Products
    .Where(product => productIds.Contains(product.Id))
    .ToListAsync();
var productMap = products.ToDictionary(product => product.Id);
```

The service then uses the dictionary inside the item loop to find each product and calculate its contribution to the order total. This avoids a database query per item while preserving the existing quantity and product-ID validation. The same batch-lookup approach is used when updating an order.

**Takeaway:** make database I/O asynchronous end to end to avoid blocking request threads, and batch related data lookups before iterating to avoid N+1 queries. Async I/O and query-count reduction address different bottlenecks and work well together.

## In-memory product cache

The application registers ASP.NET Core's in-memory cache with `builder.Services.AddMemoryCache()`. `OrderService` and `ProductService` receive the shared `IMemoryCache` through dependency injection.

When creating or updating an order, `OrderService` checks the `"products"` cache entry. On a cache miss, it queries products matching the requested product IDs, stores the resulting list under that key for five minutes, and builds a dictionary for order-item lookups. A cache hit avoids that database query. Creating a product saves it to the database and then removes the `"products"` entry so the next order operation reloads product data.

**Current implementation caveat:** the `"products"` key is shared, but a cache miss stores only the products requested by that particular order. A later order requesting a different product may hit that partial list and incorrectly treat the product as missing. Also, product listing and individual-product reads in `ProductService` still query the database directly; they do not read from this cache. To make the order cache reliable, cache all products under this key or use a key that represents the requested product IDs, and ensure invalidation matches the chosen strategy.

`IMemoryCache` is local to this application process. It is suitable for a single instance, but separate application instances do not share entries or invalidations.
