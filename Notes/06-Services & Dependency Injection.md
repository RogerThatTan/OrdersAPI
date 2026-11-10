# Services and Dependency Injection

## Why use a service layer?

A controller should coordinate HTTP requests and responses. It should not
contain all of the application's business logic or data-access logic.

A controller that handles HTTP concerns, validation, business rules, and data
storage becomes a **fat controller**:

```text
Controller -> HTTP + validation + business logic + data storage
```

Fat controllers create several problems:

1. **Poor isolation:** The code is harder to test because multiple concerns are
   combined.
2. **Limited reuse:** Business logic cannot be easily reused by another
   controller or application component.
3. **Broad changes:** A small business-rule change can affect routing,
   validation, and data-handling code in the same class.
4. **Controller bottlenecks:** Controllers become large and difficult to
   maintain.

A service layer separates these responsibilities:

```text
Big controller -> Thin controller -> Service layer -> Repository -> Database
```

The current project has introduced `OrderService` between
`OrdersController` and the in-memory order collection.

## Controller responsibilities

`OrdersController` is responsible for:

- Receiving HTTP requests.
- Reading route and body values.
- Calling `OrderService`.
- Returning HTTP responses such as `200 OK`, `201 Created`, `400 Bad Request`,
  and `404 Not Found`.
- Translating service exceptions into HTTP responses.

The controller no longer creates orders or searches the order collection
directly. Instead, it delegates those operations to the service:

```csharp
var order = _orderService.CreateOrder(request);
return CreatedAtAction(
    nameof(GetOrder),
    new { id = ((dynamic)order).Id },
    order);
```

## `OrderService`

The service is located at `OrdersAPI/Services/OrderService.cs`.

It currently stores orders in a static in-memory collection:

```csharp
private static List<object> _orders = new List<object>();
```

This means the data is shared while the application is running, but it is
lost whenever the application restarts. A repository and database can replace
this collection later without moving business rules back into the controller.

### Get all orders

`GetOrders` returns the current in-memory order collection:

```csharp
public List<object> GetOrders()
{
    return _orders;
}
```

The controller returns this result as an HTTP `200 OK` response.

### Get one order

`GetOrder` validates the identifier and searches the collection:

```csharp
public object? GetOrder(int id)
{
    if (id < 0)
    {
        throw new ArgumentException("Invalid order id");
    }

    return _orders.FirstOrDefault(
        item => ((dynamic)item).Id == id);
}
```

The service returns `null` when no order matches the identifier. The
controller converts that result into `404 Not Found`.

When the identifier is negative, the service throws an `ArgumentException`.
The controller catches that exception and returns `400 Bad Request` with the
exception message.

### Create an order

`CreateOrder` applies business rules, calculates the total price, creates the
order, and stores it:

```csharp
public object CreateOrder(CreateOrderRequest request)
{
    if (request.Items.Count > 10)
    {
        throw new ArgumentException(
            "Cannot order more than 10 items");
    }

    decimal totalPrice = 0;

    foreach (var item in request.Items)
    {
        totalPrice += item.Price * item.Quantity;
    }

    var order = new
    {
        Id = _orders.Count + 1,
        Items = request.Items,
        TotalPrice = totalPrice
    };

    _orders.Add(order);
    return order;
}
```

The current business rules are:

- An order cannot contain more than 10 items.
- Each item's price is multiplied by its quantity.
- The calculated value is stored as `TotalPrice`.
- The order identifier is generated from the current collection count.

The service also logs the number of items when an order is created:

```csharp
Console.WriteLine(
    "Creating order with {0} items",
    request.Items.Count());
```

For production code, this message should eventually use the application's
logging abstraction instead of writing directly to the console.

## Error handling between the service and controller

The service does not return HTTP-specific types. It throws an
`ArgumentException` when a business rule or identifier rule fails:

```text
Service throws ArgumentException
    -> Controller catches the exception
    -> Controller returns HTTP 400 Bad Request
```

This keeps `IActionResult`, `BadRequest`, and `NotFound` in the controller
instead of coupling the service to ASP.NET Core MVC.

## Order item price

`OrderItem` now includes a `Price` property:

```csharp
public class OrderItem
{
    public int productId { get; set; }
    public int Quantity { get; set; }
    public int Price { get; set; }
}
```

`OrderService` uses `Price` and `Quantity` to calculate `TotalPrice`.
Validation rules for `Price` should be added if prices must be positive or
must use a specific currency representation.

## Current dependency-injection status

The service is currently instantiated directly in the controller:

```csharp
private readonly OrderService _orderService = new OrderService();
```

This is service extraction, but it is not constructor dependency injection.
The controller still decides which concrete service implementation to create.

The next step would be to register and inject the service through ASP.NET
Core's built-in dependency-injection container:

```csharp
builder.Services.AddScoped<OrderService>();
```

Then update the controller constructor:

```csharp
private readonly OrderService _orderService;

public OrdersController(OrderService orderService)
{
    _orderService = orderService;
}
```

With this approach, the controller depends on a service supplied by the
application, making the service easier to replace or mock in tests.

## Recommended service boundary

The service should contain:

- Business rules.
- Calculations.
- Orchestration between repositories and other services.
- Domain-level exceptions.

The service should not contain:

- `IActionResult`, `Ok`, `BadRequest`, or `NotFound`.
- Route attributes such as `[HttpGet]` or `[HttpPost]`.
- HTTP request or response objects.
- Controller-specific formatting.

The current `OrderService` follows this boundary for its business operations.
Its in-memory collection can later be moved behind a repository while keeping
the controller thin.

## Why dependency injection exists

Dependency injection separates using a dependency from deciding how and where
that dependency is created.

The main benefits are:

- **Loose coupling:** Classes depend on contracts instead of concrete
  implementations.
- **Flexibility:** The implementation can be changed without changing the
  consuming class.
- **Testability:** Test doubles can be supplied during unit tests.
- **Maintainability:** Object-creation logic stays in the application's
  composition root.

## Core idea: do not create, request

Instead of creating a dependency inside a controller:

```csharp
private readonly OrderService _orderService = new OrderService();
```

the controller should request the dependency through its constructor:

```csharp
private readonly IOrderService _orderService;

public OrdersController(IOrderService orderService)
{
    _orderService = orderService;
}
```

The dependency-injection container then creates and supplies the registered
implementation.

## Step 1: Introduce an abstraction

Create an `IOrderService` interface and make `OrderService` implement it:

```csharp
public interface IOrderService
{
    List<object> GetOrders();
    object? GetOrder(int id);
    object CreateOrder(CreateOrderRequest request);
}

public class OrderService : IOrderService
{
    // Service implementation
}
```

Introducing `IOrderService` provides these benefits:

1. The controller depends on an abstraction.
2. Multiple service implementations can be introduced.
3. The implementation can be replaced without changing the controller.
4. The controller is decoupled from how the service is created.

## Dependency injection as system wiring

Dependency injection is the way the application is wired together. A central
composition root decides:

- Which dependencies to create.
- Which implementation to use for each abstraction.
- How those dependencies should be supplied to consuming classes.

This shifts object-creation responsibility away from individual classes and
into system composition. Classes focus on their own behavior while the
application configures how those classes work together.

This matters because it provides:

1. **Easy implementation replacement:** A registered implementation can be
   changed without modifying its consumers.
2. **Isolated testing:** Tests can provide a fake or mock dependency.
3. **Clear separation of concerns:** Business classes do not manage their own
   dependencies.
4. **A scalable architecture foundation:** Additional services and
   repositories can be registered consistently as the application grows.

For this project, `Program.cs` is the composition root where service
registrations belong:

```csharp
builder.Services.AddScoped<IOrderService, OrderService>();
```

The controller then receives the selected implementation through its
constructor instead of creating `OrderService` directly.
