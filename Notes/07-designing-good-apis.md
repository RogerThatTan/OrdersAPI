# Designing Good APIs with DTOs

## Main idea

If changing an internal model breaks your clients, the API design is too
tightly coupled.

Use **DTOs (Data Transfer Objects)** to create a contract layer:

- **DTO**: The data shape exposed to or accepted from the client.
- **Mapping**: The translation between a DTO and an internal model.
- **Domain model**: Internal business data that can change safely.

> Control what enters and leaves your system.

## Order API example

### Creating an order

The client sends a `CreateOrderRequest`:

```json
{
  "items": [{ "productId": 1, "quantity": 2 }]
}
```

The service maps each request item to an internal `OrderItem`, calculates the
total price, and creates an internal `Order`:

```text
Client JSON
    ↓
CreateOrderRequest  (input DTO)
    ↓ mapping and business rules
Order                (internal domain model)
```

### Returning an order

The controller maps the internal `Order` to `OrderResponse` before returning
data to the client:

```text
Order                 (internal domain model)
    ↓ mapping
OrderResponse         (output DTO)
    ↓
Client JSON
```

`OrderResponse` exposes only the fields the API promises:

```csharp
public class OrderResponse
{
    public int Id { get; set; }
    public decimal TotalPrice { get; set; }
}
```

The internal `Order` can later gain fields such as `CreatedAt` or
`InternalNote` without automatically exposing them to clients.

## Contract boundary

```text
Client
  ↕
DTOs (CreateOrderRequest / OrderResponse)
  ↕
Mapping layer
  ↕
Domain models (Order / OrderItem)
```

DTOs plus mapping create a stable API contract and allow the domain model to
evolve independently.

## Design principle

For a request:

```text
Client
  ↓
Controller
  ↓
Input DTO (CreateOrderRequest)
  ↓
Service and mapping
  ↓
Domain model (Order)
  ↓
Database or data store
```

For a response, the direction is reversed:

```text
Database or data store
  ↓
Domain model (Order)
  ↓
Service
  ↓
Output DTO (OrderResponse)
  ↓
Controller
  ↓
Client
```
