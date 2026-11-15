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
