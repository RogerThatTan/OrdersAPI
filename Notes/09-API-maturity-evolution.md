# API Maturity Evolution

The products endpoint applies query operations in this order:

```text
Filter -> Sort -> Pagination
```

This order ensures that filtering and sorting are applied to the complete
dataset before the requested page is selected.

## Products Endpoint

The endpoint supports pagination, filtering by minimum price, and sorting by
price:

```http
GET /api/Products?page=2&pageSize=25&minPrice=50&sortBy=price_desc
```

Available `sortBy` values are:

- `price_asc`
- `price_desc`

All query parameters are optional:

```http
GET /api/Products
```

The default values are `page = 1` and `pageSize = 10`.

## Controller

`ProductsController` reads the query parameters and passes them to the product
service:

```csharp
[HttpGet]
public IActionResult GetProducts(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] decimal? minPrice = null,
    [FromQuery] string? sortBy = null)
{
    var products = _productService.GetProducts(
        page,
        pageSize,
        minPrice,
        sortBy);

    var response = _mapper.Map<List<ProductResponse>>(products);

    var finalResponse = new ApiResponse<List<ProductResponse>>
    {
        Data = response,
        Message = "Products retrieved successfully"
    };

    return Ok(finalResponse);
}
```

## Filtering

The `minPrice` parameter filters products whose price is greater than the
provided value:

```csharp
if (minPrice.HasValue)
{
    query = query.Where(item => item.Price > minPrice.Value);
}
```

For example:

```http
GET /api/Products?minPrice=100
```

## Sorting

The `sortBy` parameter supports ascending and descending price sorting:

```csharp
if (sortBy != null)
{
    var sortString = sortBy.ToLower();

    switch (sortString)
    {
        case "price_asc":
            query = query.OrderBy(item => item.Price);
            break;
        case "price_desc":
            query = query.OrderByDescending(item => item.Price);
            break;
    }
}
```

## Pagination

Pagination breaks a large dataset into smaller responses:

1. Breaks the dataset into pages.
2. Returns only a subset per request.
3. Reduces payload size.
4. Makes response performance more predictable.

The current implementation applies pagination after filtering and sorting:

```csharp
query = query
    .Skip((page - 1) * pageSize)
    .Take(pageSize);

var products = query.ToList();
```

The service contract exposes all supported query parameters:

```csharp
List<Product> GetProducts(
    int page,
    int pageSize,
    decimal? minPrice = null,
    string? sortBy = null);
```

## Original Pagination Implementation

Before filtering and sorting were added, pagination was implemented directly
with `Skip` and `Take`:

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

This implementation is preserved here as the original pagination approach.
