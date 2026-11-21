# Production Stability: Error Handling and Logging

Failure handling is not a feature-level concern. It is a system-level
responsibility.

The middleware pipeline owns logging and the common failure response, so
unexpected exceptions do not need separate handling in every controller.

## Request Logging

`RequestLoggingMiddleware` wraps the rest of the request pipeline in a
`try/catch` block:

```text
Request -> Log request -> Call the next middleware -> Log response
                     |
                     -> If an exception occurs -> Log error -> Return HTTP 500
```

The middleware:

- Logs the request path before forwarding it.
- Calls `_next(context)` to continue the pipeline.
- Logs the response status code after the request has been processed.
- Catches an unexpected exception, sets the response status to `500`, and
  returns a JSON error message.

```json
{
  "message": " Something went wrong"
}
```

## Failure Ownership

Controllers may handle known, expected exceptions and convert them into
appropriate responses. For example, `GetOrder` catches
`ArgumentException` and returns HTTP 400.

Unexpected exceptions are handled by `RequestLoggingMiddleware`. A
simulated failure can verify this behavior by throwing an exception for
`GET /api/orders/-1`.

# Rate Limiting: Protecting the API

When traffic becomes a problem, not every request should be allowed to reach
the application. Rate limiting is a system-level stability mechanism that
controls how the API behaves under excessive traffic.

## Fixed-Window Configuration

The API registers a fixed-window policy named `"Fixed"`:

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

- Each fixed window is ten seconds long.
- At most five requests are allowed in one window.
- Requests above the limit are rejected by the rate-limiter middleware.
- Rejected requests receive the following JSON response:

```json
{
  "message": "Too many requests. Please try again later."
}
```

## Applying the Policy

Rate limiting is added to the request pipeline and applied to all controller
endpoints:

```csharp
app.UseRateLimiter();
app.MapControllers().RequireRateLimiting("Fixed");
```

The `"Fixed"` policy therefore limits traffic consistently across the API,
preventing a burst of requests from overwhelming application resources.

# Configuration and Environment: Making the System Flexible

Environment-specific settings keep infrastructure and security values outside
the application code. ASP.NET Core loads configuration from files such as
`appsettings.json` and `appsettings.Development.json`, then exposes values
through `builder.Configuration`.

## Development configuration

The Development environment settings are stored in
`appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=ROGERTHATTAN;Database=OrderDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "this-is-a-very-strong-secret-key-12345"
  }
}
```

The base `appsettings.json` currently contains shared logging and host
settings. Environment-specific values loaded by Development can override
matching base settings.

## Reading configuration in `Program.cs`

The database connection is read from the configuration provider:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
```

The JWT signing key is also read from configuration instead of being
embedded in the authentication registration:

```csharp
var jwtKey = builder.Configuration["Jwt:Key"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey))
        };
    });
```

This separation allows a deployment to provide a different connection string
or JWT key without changing `Program.cs`. Sensitive production secrets should
come from environment variables or a secure secret store rather than be
committed in source-control configuration files.

# Health Checks

Health checks give an application a simple way to report whether its
dependencies are available. The API uses EF Core's database health check to
verify that `AppDbContext` can communicate with the configured SQL Server
database.

## Installing the EF Core health-check package

Install `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`
with the other .NET 10 packages:

```shell
dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore --version 10.0.7
```

## Registering the database check

Register the health-check services after the `AppDbContext` registration:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();
```

`AddDbContextCheck<AppDbContext>()` registers a readiness check that attempts
to connect to the database through the application's `AppDbContext`.

## Exposing the health endpoint

Map the health checks to the `/health` route in the HTTP request pipeline:

```csharp
app.MapHealthChecks("/health");
```

The endpoint is available at `/health`. A successful check is reported as
`Healthy` and an unavailable or failing database is reported as `Unhealthy`.
