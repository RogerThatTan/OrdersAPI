# OrdersAPI Notes

## Project setup

The application is an ASP.NET Core Web API. Its main configuration is in
`OrdersAPI/Program.cs`.

### Swagger setup

Swagger is provided by the following NuGet packages:

- `Microsoft.AspNetCore.OpenApi`
- `Swashbuckle.AspNetCore.Swagger`
- `Swashbuckle.AspNetCore.SwaggerGen`
- `Swashbuckle.AspNetCore.SwaggerUI`

The Swagger services are registered in `Program.cs` with:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

The `AddEndpointsApiExplorer` service discovers API endpoints for the OpenAPI
document. `AddSwaggerGen` generates the Swagger document and provides the
services used by Swagger UI.

## How `Program.cs` works

`Program.cs` is the application's entry point. It prepares the application,
registers services, builds the web application, configures the request
pipeline, maps endpoints, and starts the server.

```text
Create builder
    -> Register services
    -> Build application
    -> Configure middleware
    -> Map controller endpoints
    -> Run application
```

### 1. Create the builder

```csharp
var builder = WebApplication.CreateBuilder(args);
```

`WebApplication.CreateBuilder` creates the application builder and loads
configuration, logging, dependency injection, and environment settings. The
`args` parameter passes command-line arguments to the application.

### 2. Register services

```csharp
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

These registrations add capabilities to the dependency injection container:

- `AddControllers` enables controller discovery, model binding, routing, and
  JSON request/response handling.
- `AddEndpointsApiExplorer` makes API endpoints available to OpenAPI tools.
- `AddSwaggerGen` generates Swagger documentation.

The project also contains a commented-out OpenAPI registration:

```csharp
// builder.Services.AddOpenApi();
```

The current project uses Swashbuckle instead, so this registration is not
needed at the moment.

### 3. Build the application

```csharp
var app = builder.Build();
```

`Build` creates the `WebApplication` using the services registered above.
After this point, middleware and endpoints can be added to the request
pipeline.

## Middleware implementation

Middleware processes HTTP requests and responses. The order in `Program.cs`
matters because each component runs in the order it is registered.

```text
Request
  -> Swagger middleware (Development only)
  -> HTTPS redirection
  -> Authorization
  -> Controller endpoint
  -> Response
```

### Swagger middleware

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Swagger and Swagger UI are enabled only in the `Development` environment.
`UseSwagger` serves the generated OpenAPI document, while `UseSwaggerUI`
serves the browser-based interface for testing the API.

### HTTPS redirection

```csharp
app.UseHttpsRedirection();
```

This redirects HTTP requests to HTTPS. The local HTTPS URL is configured in
`OrdersAPI/Properties/launchSettings.json`.

### Authorization

```csharp
app.UseAuthorization();
```

This adds authorization processing to the pipeline. The current API does not
define authentication or authorization policies, but this middleware is ready
for those policies to be added later.

### Controller endpoints

```csharp
app.MapControllers();
```

This maps controller actions to their routes. For example,
`OrdersController` uses `[Route("api/[controller]")]`, so its endpoints are
available under `/api/orders`.

The project also includes a custom request-logging middleware in addition to
ASP.NET Core's built-in middleware.

## Start the application

```csharp
app.Run();
```

`Run` starts the web server and keeps the application listening for requests.
The configured local URLs are:

- `http://localhost:5133`
- `https://localhost:7069`

## CORS

Cross-Origin Resource Sharing (CORS) allows a frontend hosted on a different
origin, such as a different port or domain, to call this API.

### Step 1: Register a CORS policy

In `Program.cs`, the `AllowAll` policy is registered in the services
container:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

This current development policy allows requests from any origin, with any HTTP
method and any request header.

### Step 2: Add CORS to the request pipeline

The policy is activated after HTTPS redirection:

```csharp
app.UseHttpsRedirection();
app.UseCors("AllowAll");
```

Registering `UseCors` makes the configured CORS headers available when the API
responds to frontend requests. It must be placed before controller endpoints
are mapped.

## Custom request-logging middleware

The project also includes `RequestLoggingMiddleware`. It writes a message
before the request continues and another message after the response returns.

It is added to the pipeline with:

```csharp
app.UseMiddleware<RequestLoggingMiddleware>();
```

Because it is registered before `app.MapControllers()`, the execution flow is:

```text
Request
  -> HTTPS redirection
  -> CORS
  -> Authorization
  -> RequestLoggingMiddleware: "Before request"
  -> Controller
  -> RequestLoggingMiddleware: "After response"
  -> Response
```

## Changes made in `Program.cs`

1. Added `using OrdersAPI.Middleware;` so the custom middleware can be used.
2. Registered controllers with `AddControllers()`.
3. Registered endpoint API exploration and Swagger generation.
4. Added the `AllowAll` CORS policy with:
   - `AllowAnyOrigin()`
   - `AllowAnyMethod()`
   - `AllowAnyHeader()`
5. Built the application with `builder.Build()`.
6. Enabled Swagger and Swagger UI only in the Development environment.
7. Added HTTPS redirection with `UseHttpsRedirection()`.
8. Activated the CORS policy with `UseCors("AllowAll")`.
9. Added authorization middleware with `UseAuthorization()`.
10. Added `RequestLoggingMiddleware` before controller execution.
11. Mapped controller routes with `MapControllers()`.
12. Started the application with `app.Run()`.

## Complete `Program.cs`

```csharp
using OrdersAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.UseMiddleware<RequestLoggingMiddleware>();
app.MapControllers();

app.Run();
```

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

## Validation approaches

Validation checks whether incoming request data follows the rules required by
the application. For example, an order must contain items and each item must
have a valid product ID and positive quantity.

### 1. Manual validation

Manual validation puts the rules directly inside the controller action.

```csharp
[HttpPost]
public IActionResult CreateOrder([FromBody] CreateOrderRequest? request)
{
    if (request is null ||
        request.Items is null ||
        request.Items.Count == 0)
    {
        return BadRequest("An order must contain at least one item.");
    }

    return Ok(request);
}
```

This is easy to understand for one small rule, but the controller becomes
larger as more rules are added. The same rule can also be accidentally
duplicated across multiple endpoints.

### 2. Built-in validation with data annotations

Data annotations provide declarative validation on a DTO. The rules are
declared beside the DTO properties instead of being written in the controller.

```csharp
using System.ComponentModel.DataAnnotations;

public class CreateOrderRequest
{
    [Required]
    [MinLength(1)]
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
```

Because controllers use `[ApiController]`, invalid model state is normally
automatically returned as an HTTP `400 Bad Request` response before the action
executes.

Data annotations are a good default for simple, property-level rules. They
are less convenient for complex conditions involving several properties or
rules that depend on external services.

### 3. FluentValidation

FluentValidation is a scalable rule engine that keeps complex validation rules
in dedicated validator classes. If the package is not available through the
Visual Studio NuGet UI, install it from the terminal:

```powershell
dotnet add package FluentValidation.AspNetCore
```

Run the command from the directory containing `OrdersAPI.csproj`.

#### Step 1: Create a validator class

Create a `Validators` folder and add
`CreateOrderRequestValidator.cs`:

```csharp
using FluentValidation;
using OrdersAPI.Models;

namespace OrdersAPI.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    public CreateOrderRequestValidator()
    {
        RuleFor(request => request.Items)
            .NotNull()
            .NotEmpty()
            .WithMessage("An order must contain at least one item.");

        RuleForEach(request => request.Items)
            .SetValidator(new OrderItemValidator());
    }
}

public class OrderItemValidator : AbstractValidator<OrderItem>
{
    public OrderItemValidator()
    {
        RuleFor(item => item.productId)
            .GreaterThan(0)
            .WithMessage("Product ID must be greater than zero.");

        RuleFor(item => item.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than zero.");
    }
}
```

#### Step 2: Register FluentValidation in `Program.cs`

Add the FluentValidation namespace and register validators with dependency
injection:

```csharp
using FluentValidation;

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();
```

The validators can then be resolved by the application. Depending on the
package version and integration style, validation can be invoked manually in
the controller or through the package's ASP.NET Core auto-validation
integration. When using auto-validation, follow the package version's current
registration API and avoid registering both competing validation pipelines.

#### Step 3: Use the validator manually when needed

Manual invocation is explicit and works even when automatic integration is not
configured:

```csharp
private readonly IValidator<CreateOrderRequest> _validator;

public OrdersController(IValidator<CreateOrderRequest> validator)
{
    _validator = validator;
}

[HttpPost]
public async Task<IActionResult> CreateOrder(
    [FromBody] CreateOrderRequest request)
{
    var result = await _validator.ValidateAsync(request);

    if (!result.IsValid)
    {
        return BadRequest(result.Errors);
    }

    return Ok(request);
}
```

FluentValidation is useful when rules are numerous, reusable, conditional,
cross-property, or likely to change frequently.

### 4. Validation as a pipeline concern

Validation can also be moved out of controllers into an MVC action filter. The
filter runs before the controller action and returns `400 Bad Request` when
model state is invalid.

#### Step 1: Create a `Filters` folder

Create `Filters/ValidationFilter.cs`:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace OrdersAPI.Filters;

public class ValidationFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (!context.ModelState.IsValid)
        {
            context.Result = new BadRequestObjectResult(context.ModelState);
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
```

`IActionFilter` exposes a method before the action executes and another method
after it executes. Setting `context.Result` stops the action from running and
returns the validation response immediately.

#### Step 2: Register the filter in `Program.cs`

Register it globally:

```csharp
using OrdersAPI.Filters;

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});
```

The filter can also be applied to one controller or one action with
`[ServiceFilter(typeof(ValidationFilter))]` after registering it in the
dependency injection container. Global registration is convenient when every
controller should use the same validation behavior.

## Validation comparison

| Approach | How it works | Best use | Advantages | Limitations |
| --- | --- | --- | --- | --- |
| Manual validation | Controller checks values with `if` statements | One or two simple rules in a small endpoint | Fast to write and very explicit | Repeats logic and makes controllers harder to maintain |
| Data annotations | Attributes such as `[Required]` and `[Range]` are placed on DTO properties | Simple property-level DTO rules | Built into ASP.NET Core, easy to discover, automatic with `[ApiController]` | Limited for complex, conditional, or external-service rules |
| FluentValidation | Dedicated validator classes define fluent rules | Medium-to-large applications with reusable or complex rules | Scalable, testable, readable, supports conditions and cross-property rules | Requires a package and registration; integration must be configured consistently |
| Pipeline validation | An `IActionFilter` checks model state before actions run | Enforcing one validation behavior across many controllers | Centralized behavior and thin controllers | Can hide execution flow and is tied to MVC/action-filter processing |

### Which approach should be used?

- Use **manual validation** for a very small endpoint with a single local rule.
- Use **data annotations** for simple DTO constraints such as required values,
  ranges, string lengths, and regular expressions.
- Use **FluentValidation** when the application has many rules, nested DTOs,
  conditional logic, reusable validators, or cross-property validation.
- Use **pipeline validation** when validation should be enforced consistently
  for many controllers without repeating the same model-state check.

These approaches can be combined carefully. For example, data annotations can
handle basic DTO constraints while FluentValidation handles business rules.
Avoid implementing the same rule in multiple places because error messages and
maintenance can become inconsistent.
