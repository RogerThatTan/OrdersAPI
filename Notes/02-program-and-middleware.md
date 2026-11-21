# Program.cs and Middleware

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

## 1. Create the builder

```csharp
var builder = WebApplication.CreateBuilder(args);
```

`WebApplication.CreateBuilder` creates the application builder and loads
configuration, logging, dependency injection, and environment settings. The
`args` parameter passes command-line arguments to the application.

## 2. Register services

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

### Fixed-window rate limiting

The application registers a fixed-window rate limiter in the dependency
injection container:

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("Fixed", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromSeconds(10);
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            message = "Too many requests. Please try again later."
        }, token);
    };
});
```

- `"Fixed"` is the name of the rate-limiter policy.
- `PermitLimit = 5` allows five permits for each fixed time window.
- `Window = TimeSpan.FromSeconds(10)` defines the window as ten seconds.
- `OnRejected` runs whenever a request exceeds the configured limit.
- The rejection response uses JSON content and returns:

```json
{
  "message": "Too many requests. Please try again later."
}
```

This registration prepares the `Fixed` policy for use by the application. The
policy must be activated with `app.UseRateLimiter()` and applied to an
endpoint or controller before requests will be rate limited.

### Activate and apply rate limiting

The rate-limiter middleware is added to the request pipeline with:

```csharp
app.UseRateLimiter();
```

The `"Fixed"` policy is then applied to all controller endpoints:

```csharp
app.MapControllers().RequireRateLimiting("Fixed");
```

When a controller endpoint receives more than five requests within ten
seconds, `OnRejected` sends the configured JSON response instead of continuing
to the controller action.

## 3. Build the application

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

## Start the application

```csharp
app.Run();
```

`Run` starts the web server and keeps the application listening for requests.
The configured local URLs are:

- `http://localhost:5133`
- `https://localhost:7069`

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
11. Registered the `"Fixed"` rate-limiter policy:
   - Maximum of five requests per fixed window.
   - Fixed window length of ten seconds.
12. Activated rate limiting with `UseRateLimiter()`.
13. Applied the `"Fixed"` policy to controller routes with
    `RequireRateLimiting("Fixed")`.
14. Started the application with `app.Run()`.

## Complete `Program.cs`

```csharp
using OrdersAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("Fixed", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromSeconds(10);
    });

    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.ContentType = "application/json";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            message = "Too many requests. Please try again later."
        }, token);
    };
});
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
app.UseRateLimiter();
app.MapControllers().RequireRateLimiting("Fixed");

app.Run();
```
