# Resilience and Failure-Aware APIs

Resilient APIs are designed to tolerate failures from external dependencies,
slow operations, repeated requests, and service overload. This project applies
some resilience mechanisms and leaves others as explicit follow-up work.

## Retry: recover from transient failures

Order creation calls `PaymentService.ProcessPayment` before saving the order.
The current `OrderService.CreateOrder` implementation retries a failed payment
up to three times:

```csharp
int retries = 3;
var paymentResult = false;

while (retries > 0)
{
    var paymentTask = _paymentService.ProcessPayment(totalPrice);

    if (await Task.WhenAny(paymentTask, Task.Delay(1000)) == paymentTask)
    {
        paymentResult = paymentTask.Result;
    }

    if (paymentResult)
    {
        break;
    }

    retries--;
}

if (!paymentResult)
{
    throw new Exception("Payment Failed");
}
```

Retries are appropriate only for transient failures. They do not mean that
every request or exception should be retried. A production retry strategy
should include a small retry limit and a delay between attempts, often with
jitter to prevent many clients from retrying at the same time.

## Timeout: limit waiting time

Each payment attempt is given a one-second waiting window:

```csharp
if (await Task.WhenAny(paymentTask, Task.Delay(1000)) == paymentTask)
{
    paymentResult = paymentTask.Result;
}
```

If `ProcessPayment` does not complete within one second, the attempt is treated
as unsuccessful and the retry loop continues. The timeout is important because
a downstream service can otherwise hold a request open indefinitely.

The payment adaptor itself waits three seconds before returning a random
success or failure:

```csharp
await Task.Delay(3000);
return new Random().Next(0, 2) == 1;
```

Because the adaptor takes three seconds and the caller allows one second, the
payment task normally exceeds the timeout. `Task.Delay(1000)` does not cancel
the payment task, so the underlying payment operation may continue after a
timeout. For real work, pass a `CancellationToken` through the timeout path and
cancel the downstream HTTP or I/O operation.

Also use `Task` and `await` for resilience decisions instead of reading
`Task.Result`. For example:

```csharp
paymentResult = await paymentTask;
```

This preserves exceptions and asynchronous behavior correctly.

## Idempotency: protect against repeated operations

Retries and client repeats can cause duplicate side effects. For a write
operation, an idempotency key identifies one logical operation: when a client
repeats the request with the same key, the API should return the result of the
first successful request rather than create another order or charge.

Both order-create controller versions accept an `idempotencyKey` header
parameter and pass it to `OrderService.CreateOrder`. The service checks
`IMemoryCache` before doing any work and, after payment succeeds and the order
is saved, caches the resulting `Order` under that key for five minutes.
Requests with a cached key therefore return that order without repeating the
payment or database insert during that period.

This is a basic, process-local implementation, not durable idempotency:

- The cache is lost on application restart and is not shared across multiple
  API instances. A retry routed to another instance can create a second order.
- The key is cached only after the payment and database save complete. Two
  simultaneous requests can both miss the cache and run the side effects.
- The request body is not stored or fingerprinted. Reusing a key with
  different order contents returns the first order instead of reporting a
  conflict.
- The payment adaptor does not receive or persist the key. If payment succeeds
  but saving the order fails, a retry can charge again.
- The key is not validated for presence or format, and the controller does not
  explicitly map the parameter to the conventional `Idempotency-Key` header
  name.

A typical client request uses a unique key for each logical operation:

```http
POST /api/v1/orders
Idempotency-Key: 6f9d8c72-6f7e-4a74-a0cc-1c45a7dc2201
```

For production, explicitly bind and validate this header. Persist the key,
request fingerprint, operation status, and original response in shared durable
storage; enforce uniqueness atomically so concurrent requests cannot both
claim the same key. Return the stored response for a replay, and reject reuse
with a different request body. Pass the key to the payment provider as well,
when supported, and use transactions or an outbox/consistent workflow to
address failures between payment and order persistence.

Idempotency is especially important for operations such as `POST` that create
resources or trigger payments. It complements—not replaces—timeouts and
bounded retries.

## Failures should produce explicit results

The order service throws `Payment Failed` after the retry loop exhausts. The
payment response is currently not an HTTP-specific result, and controllers do
not have a dedicated catch for it. A future implementation should map expected
payment failures to an explicit API response, such as `502 Bad Gateway` or
`503 Service Unavailable`, while using `500 Internal Server Error` only for
unexpected server defects.

The create-order and update-order controllers already catch
`ArgumentException` and return `400 Bad Request` for validation and domain
errors. The `GetOrder` route also returns `404 Not Found` when an order does
not exist.

## Load protection

The API also provides system-level resilience controls:

- Fixed-window rate limiting allows five requests per ten-second window under
  the named `"Fixed"` policy.
- Rejected requests receive `429 Too Many Requests`-style behavior from the
  configured rejection handler with a JSON message.
- The `/health` endpoint reports database readiness through
  `AddDbContextCheck<AppDbContext>()`.
- Request logging middleware provides visibility into API traffic.

These controls reduce overload and support monitoring, but they do not replace
retry, timeout, or idempotency behavior in downstream service calls.

## Resilience summary

| Control | Purpose | Current state |
| --- | --- | --- |
| Retry | Recover from transient payment failures | Implemented with at most three attempts |
| Timeout | Stop waiting on a slow payment response | Implemented with a one-second wait |
| Idempotency | Prevent duplicate orders or payments | Five-minute, process-local cache; concurrency and durability gaps remain |
| Cancellation | Stop work when the request or timeout ends | Not implemented |
| Rate limiting | Protect the API from excessive traffic | Implemented for controller endpoints |
| Health checks | Report database availability | Implemented at `/health` |

**Takeaway:** use retries and timeouts together, make retries bounded,
cancellations explicit, and write operations idempotent. A failed dependency
should produce a controlled, observable API response rather than an
indeterminate or duplicated operation.
