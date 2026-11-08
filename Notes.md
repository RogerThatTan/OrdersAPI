Project Setup

Swagger

1. Download packages from Nuget Manager
   Swashbuckle.AspNetCoreSwagger by domaindrivendev
   Swashbuckle.AspNetCoreSwaggerGen by domaindrivendev
   Swashbuckle.AspNetCoreSwaggerUl by domaindrivendev
2. Add builder function of them in the program.cs file

Controller = Entry Point of your System

1. Recieve HTTP request
2. Map route -> Executable Code
3. First layer of API Interaction
4. Everything starts from now

Pipeline lives in `Program.cs`

## Middleware implementation

The middleware pipeline is configured after the application is built:

```csharp
var app = builder.Build();
```

Requests pass through the pipeline in the order the middleware is registered:

```text
Request
  -> Swagger middleware (Development only)
  -> HTTPS redirection
  -> Authorization
  -> Controller endpoint
  -> Response
```

### 1. Swagger middleware

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

Swagger and Swagger UI are enabled only when the application environment is
`Development`. This keeps the interactive API documentation out of other
environments unless it is explicitly enabled.

### 2. HTTPS redirection

```csharp
app.UseHttpsRedirection();
```

Requests made over HTTP are redirected to HTTPS. This ensures that API traffic
uses the secure protocol configured in `launchSettings.json`.

### 3. Authorization

```csharp
app.UseAuthorization();
```

This adds authorization processing to the request pipeline. The current API
does not define authentication or authorization policies, so the middleware is
ready for those policies to be added later.

### 4. Controller endpoints

```csharp
app.MapControllers();
```

This maps controller actions to HTTP routes. For example,
`OrdersController` uses `[Route("api/[controller]")]`, so its actions are
available under `/api/orders`.

There is currently no custom middleware class in the project. The application
uses ASP.NET Core's built-in middleware and endpoint mapping. A custom
middleware component can be added later for concerns such as request logging,
global exception handling, or correlation IDs.

## Complete pipeline code

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
```
