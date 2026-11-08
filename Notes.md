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
