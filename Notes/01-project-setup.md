# Project Setup

The application is an ASP.NET Core Web API. Its main configuration is in
`OrdersAPI/Program.cs`.

## Swagger setup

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

## AutoMapper installation

To install AutoMapper:

1. Open **Manage NuGet Packages** for the project.
2. Search for **AutoMapper**.
3. Select the package by **Jimmy Bogard** and install it.

AutoMapper helps map between API DTOs and internal domain models without
writing repetitive property-by-property mapping code.

## Registering AutoMapper profiles

Register the mapping profiles in `Program.cs`:

```csharp
using OrdersAPI.Mappings;

builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<OrderMappingProfile>();
});
```

`OrderMappingProfile` contains the mapping rules for orders and their DTOs.
When another profile is added, register it inside the same configuration:

```csharp
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<OrderMappingProfile>();
    config.AddProfile<ProductMappingProfile>();
});
```

Keep one `AddAutoMapper` registration and add each new profile with another
`config.AddProfile<ProfileName>()` line.

## EF Core installation

Install these NuGet packages from **Manage NuGet Packages**:

- `Microsoft.EntityFrameworkCore` version `10.0.7` by **Microsoft**
- `Microsoft.EntityFrameworkCore.Design` version `10.0.7` by **Microsoft**
- `Microsoft.EntityFrameworkCore.SqlServer` version `10.0.7` by **Microsoft**

Add the connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=ROGERTHATTAN;Database=OrderDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Register the `AppDbContext` in `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));
```

After building the application, create the database and seed the initial
products in `Program.cs`:

```csharp
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();

    if (!context.Products.Any())
    {
        context.Products.AddRange(
            new Product { Name = "Laptop", Price = 5000 },
            new Product { Name = "Mouse", Price = 100 },
            new Product { Name = "Keyboard", Price = 200 }
        );

        context.SaveChanges();
    }
}
```

## EF Core migrations

When creating the initial migration, drop the existing database first, then
create and apply the migration:

```shell
dotnet ef database drop
dotnet ef migrations add IntialCreate
dotnet ef database update
```

When adding new columns, create a new migration and apply it to the database:

```shell
dotnet ef migrations add AddOrderStatus
dotnet ef database update
```

## JWT setup

Install the required NuGet packages or from package manager :

```shell
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Microsoft.IdentityModel.Tokens
```

Add the following configuration to `Program.cs` after the `DbContext` registration:

```csharp
// JWT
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
                Encoding.UTF8.GetBytes("this-is-a-very-strong-secret-key-12345"))
        };
    });
```

Add authentication to the HTTP request pipeline before authorization and middleware in `Program.cs`:

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

## Password hashing

Install the BCrypt NuGet package for password hashing:

```shell
dotnet add package BCrypt.Net-Next
```

## Database health checks

Install the Entity Framework Core health-check package:

```shell
dotnet add package Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore --version 10.0.7
```

Register the health checks after the `AppDbContext` registration in `Program.cs`:

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();
```

Expose the health-check endpoint after building the application:

```csharp
app.MapHealthChecks("/health");
```

This check verifies that the configured `AppDbContext` can communicate with
the database. With the application running, open `/health` to view the result.
