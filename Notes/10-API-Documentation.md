# API Documentation

This document describes the HTTP API currently implemented by OrdersAPI.
Controllers are discovered through ASP.NET Core attribute routing and return
JSON responses.

## Base URL

When running locally, use the HTTPS URL configured in
`OrdersAPI/Properties/launchSettings.json`.

The API uses the following resource routes:

```text
/api/Products
/api/v1/orders
/api/v2/orders
```

## Response Envelope

Most successful responses use the generic `ApiResponse<T>` envelope:

```json
{
  "data": {},
  "message": "Operation message"
}
```

Collection endpoints return an array in `data`. The `message` describes the
operation performed.

## Products API

### Get products

```http
GET /api/Products
```

Optional query parameters:

| Parameter | Type | Default | Description |
| --- | --- | --- | --- |
| `page` | integer | `1` | Page number |
| `pageSize` | integer | `10` | Number of products to return |
| `minPrice` | decimal | none | Returns products whose price is greater than this value |
| `sortBy` | string | none | `price_asc` or `price_desc` |

Example:

```http
GET /api/Products?page=2&pageSize=25&minPrice=50&sortBy=price_desc
```

Example response:

```json
{
  "data": [
    {
      "id": 1,
      "name": "Laptop",
      "price": 5000
    }
  ],
  "message": "Products retrieved successfully"
}
```

Filtering and sorting are applied before pagination:

```text
Filter -> Sort -> Pagination
```

Unknown `sortBy` values do not apply sorting and the current service does not
reject invalid page values.

### Get a product

```http
GET /api/Products/{id}
```

Example:

```http
GET /api/Products/1
```

The response uses `ProductResponse`:

```json
{
  "data": {
    "id": 1,
    "name": "Laptop",
    "price": 5000
  },
  "message": "Product Retreived successfully"
}
```

Product IDs less than or equal to zero produce a `400 Bad Request` with the
message `Invalid Product ID`.

## Orders API

The orders API has two URL versions so that response changes can be introduced
without changing the existing v1 contract. Both versions use the same service
and order creation rules.

### Version 1 response

```http
GET /api/v1/orders
GET /api/v1/orders/{id}
POST /api/v1/orders
```

The v1 response model is:

```json
{
  "id": 1,
  "totalPrice": 125.50
}
```

### Version 2 response

```http
GET /api/v2/orders
GET /api/v2/orders/{id}
POST /api/v2/orders
```

The v2 response model is:

```json
{
  "id": 1,
  "amount": 125.50,
  "status": "Pending"
}
```

Version 2 maps the domain `TotalPrice` value to `Amount` and includes the
order `Status`. Version-specific DTOs prevent changes to v2 from changing v1
responses.

### Get all orders

```http
GET /api/v1/orders
GET /api/v2/orders
```

Successful responses contain an array of the version-specific response model:

```json
{
  "data": [
    {
      "id": 1,
      "amount": 125.50,
      "status": "Pending"
    }
  ],
  "message": "Orders Retrieved Successfully"
}
```

### Get an order

```http
GET /api/v1/orders/{id}
GET /api/v2/orders/{id}
```

Responses:

- `200 OK` when the order exists.
- `404 Not Found` when no order matches the ID.
- `400 Bad Request` when the service rejects the ID, such as a negative ID.

The v2 action declares its main response types for API metadata:

```csharp
[ProducesResponseType(typeof(ApiResponse<OrderResponseV2>), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
```

### Search orders

```http
GET /api/v1/orders/search?status=Pending
GET /api/v2/orders/search?status=Pending
```

The route currently returns the supplied `status` value directly. Search
filtering is not implemented yet.

### Create an order

```http
POST /api/v1/orders
POST /api/v2/orders
Content-Type: application/json
```

Request body:

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    }
  ]
}
```

The request must contain at least one item. The service also enforces:

- No more than 10 items in one order.
- Every quantity must be greater than zero.
- Every `productId` must refer to an existing product.

Successful creation returns `200 OK` with the version-specific order response.
Invalid request model data or business rules return `400 Bad Request`.

## Validation and Error Handling

ASP.NET Core model validation is applied through the global
`ValidateModelFilter`. Invalid request models are returned as
`400 Bad Request` responses.

The order controller converts service `ArgumentException` failures to
`400 Bad Request`. Missing orders return `404 Not Found` from the get-by-ID
actions.

## Swagger / OpenAPI

Swagger generation is registered with `AddSwaggerGen()`. In the Development
environment, the application exposes:

```text
/swagger
```

The Swagger UI provides an interactive view of the discovered controller
routes and the response metadata declared by the controllers.
