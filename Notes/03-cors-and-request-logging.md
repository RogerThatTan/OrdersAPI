# CORS and Request Logging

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
