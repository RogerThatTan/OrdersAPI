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
