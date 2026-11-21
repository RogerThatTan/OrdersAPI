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
