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

## Designing a Consistent and Predictable API

### Rule: Use the same response pattern everywhere

An API becomes easier to use when successful responses have the same structure.
Instead of returning different shapes from every action in `OrdersController`,
we use one generic response contract: `ApiResponse<T>`.

```csharp
public class ApiResponse<T>
{
    public T Data { get; set; }
    public string Message { get; set; }
}
```

The generic type `T` lets the same wrapper hold different data:

- `ApiResponse<IEnumerable<OrderResponse>>` for `GET /api/orders`
- `ApiResponse<OrderResponse>` for `GET /api/orders/{id}`
- `ApiResponse<OrderResponse>` for `POST /api/orders`

Example response:

```json
{
  "data": {
    "id": 1,
    "totalPrice": 10200
  },
  "message": "Order Created Successfully"
}
```

Now clients can always look for `data` and `message`, even when the data
inside `data` is a list or a single order. This small abstraction keeps the
API contract consistent and makes future endpoints easier to maintain.

> The current `Search` endpoint and error responses still use different
> shapes. They can be updated later if the API also introduces a standard
> error-response contract.

## Clean, Consumer-Friendly API

The models are separated by responsibility:

```text
Models/
├── Domain    - internal business models, such as Order and OrderItem
├── Request   - input DTOs received from clients
└── Response  - output DTOs returned to clients
```

## Why use AutoMapper?

AutoMapper keeps object-conversion rules in one place instead of repeating
property assignments in controllers and services.

### Before AutoMapper: manual mapping

The controller manually created an `OrderResponse` from an `Order`:

```csharp
var response = new OrderResponse
{
    Id = order.Id,
    TotalPrice = order.TotalPrice
};
```

The service also manually created each `OrderItem` from the request DTO. This
works for small models, but becomes repetitive and easy to forget when a
property is added.

```text
Controller ──manual mapping──> Response DTO
Service    ──manual mapping──> Domain model
```

### After AutoMapper: centralized mapping

The mapping rules now live in `OrderMappingProfile`:

```csharp
CreateMap<OrderItemDTO, OrderItem>();
CreateMap<Order, OrderResponse>();
```

The controller maps orders with `IMapper`:

```csharp
var response = _mapper.Map<OrderResponse>(order);
```

The service maps request items in the same way:

```csharp
orderItems.Add(_mapper.Map<OrderItem>(item));
```

### How to read these mappings

The general syntax is:

```csharp
_mapper.Map<DestinationType>(sourceObject);
```

The destination type is written inside `< >`. AutoMapper creates a new
destination object and copies values from matching source properties.

```csharp
CreateMap<OrderItemDTO, OrderItem>();
```

This registers a rule for converting an input `OrderItemDTO` into the internal
`OrderItem` domain model. Since `ProductId` and `Quantity` have matching names,
AutoMapper copies both values.

```csharp
CreateMap<Order, OrderResponse>();
```

This registers a rule for converting the internal `Order` model into the
client-facing `OrderResponse` DTO. Matching properties such as `Id` and
`TotalPrice` are copied, while internal properties are not exposed unless they
are added to the response DTO.

```csharp
var response = _mapper.Map<OrderResponse>(order);
```

This takes the `order` returned by the service and creates a new
`OrderResponse` object for the API response.

```csharp
orderItems.Add(_mapper.Map<OrderItem>(item));
```

This converts one request item into an internal `OrderItem`, then adds it to
the `orderItems` list. AutoMapper only copies data; validation, product lookup,
and price calculation remain the responsibility of the service.

```text
Client
  ↓
Controller ──IMapper──> Response DTO
  ↓
Service    ──IMapper──> Domain model
```

This reduces duplicate code, gives mapping a single source of truth, and
makes model changes easier to maintain. AutoMapper does not replace business
logic: validation, product lookup, and total-price calculation remain in the
service.
