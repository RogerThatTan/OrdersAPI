# API Maturity Evolution

## Pagination

Pagination breaks a large dataset into smaller responses:

1. Breaks the dataset into pages.
2. Returns only a subset per request.
3. Reduces payload size.
4. Makes response performance more predictable.

The products endpoint accepts `page` and `pageSize` query parameters. Both
parameters have defaults, so `GET /api/Products` returns the first 10 products.

```http
GET /api/Products?page=2&pageSize=25
```

### Controller

`ProductsController` reads the pagination values from the query string and
passes them to the product service:

```csharp
[HttpGet]
public IActionResult GetProducts(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    var products = _productService.GetProducts(page, pageSize);
    var response = _mapper.Map<List<ProductResponse>>(products);

    var finalResponse = new ApiResponse<List<ProductResponse>>
    {
        Data = response,
        Message = "Products retrieved successfully"
    };

    return Ok(finalResponse);
}
```

### Service

The service uses `Skip` to move past earlier pages and `Take` to limit the
number of products returned:

```csharp
public List<Product> GetProducts(int page, int pageSize)
{
    var products = _context.Products
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .ToList();

    return products;
}
```

The service contract exposes the same pagination parameters:

```csharp
List<Product> GetProducts(int page, int pageSize);
```

## Filtering

Filtering can be added by accepting filter parameters in the controller and
applying `Where` clauses in the service before `Skip` and `Take`.

## Sorting

Sorting can be added by applying `OrderBy` or `OrderByDescending` before
pagination. A deterministic sort should be applied before `Skip` and `Take`
so that products do not move between pages unexpectedly.
