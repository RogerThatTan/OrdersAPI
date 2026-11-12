# Controllers and Model Binding

## Controllers

A controller is the entry point for API requests. It:

1. Receives an HTTP request.
2. Matches the request to a route.
3. Executes the corresponding action method.
4. Returns an HTTP response.

For example, `OrdersController` provides:

- `GET /api/orders` to retrieve orders.
- `POST /api/orders` to create an order.

## Request data binding

ASP.NET Core model binding maps values from an HTTP request to controller
action parameters. The binding attribute tells ASP.NET Core where to find the
value.

### `[FromQuery]`

`[FromQuery]` reads values from the URL query string.

```csharp
[HttpGet("search")]
public IActionResult Search([FromQuery] string? productName)
{
    return Ok(new { productName });
}
```

Example request:

```text
GET /api/orders/search?productName=keyboard
```

Use query parameters for filtering, searching, sorting, pagination, and other
optional values that do not belong in the resource identity.

### `[FromBody]`

`[FromBody]` reads the request body and deserializes JSON into a DTO.

```csharp
[HttpPost]
public IActionResult CreateOrder([FromBody] CreateOrderRequest request)
{
    return Ok(request);
}
```

Example body:

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

Use `[FromBody]` for structured data sent with `POST`, `PUT`, or `PATCH`
requests. An action should normally bind only one complex object from the
request body.

### `[FromRoute]`

`[FromRoute]` reads a value from a route placeholder.

```csharp
[HttpGet("{id:int}")]
public IActionResult GetOrder([FromRoute] int id)
{
    return Ok(new { id });
}
```

Example request:

```text
GET /api/orders/10
```

Use route values when the value identifies the resource being accessed.
