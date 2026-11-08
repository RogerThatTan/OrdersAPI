# OrdersAPI

OrdersAPI is a small ASP.NET Core Web API for creating and retrieving orders. It targets **.NET 10** and exposes interactive Swagger documentation while running in the Development environment.

## Features

- Create orders with one or more product items.
- Retrieve all orders created during the current application run.
- Swagger UI for exploring the API in Development.
- Postman collection with example order requests.
- ASP.NET Core weather forecast sample endpoint.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Optional: [Postman](https://www.postman.com/downloads/) for importing the included collection

Verify the SDK installation:

```powershell
dotnet --version
```

## Getting started

Clone the repository and move into the project directory:

```powershell
git clone https://github.com/RogerThatTan/OrdersAPI.git
cd OrdersAPI
```

Restore dependencies and run the API:

```powershell
dotnet restore
dotnet run --project .\OrdersAPI\OrdersAPI.csproj
```

The configured Development URLs are:

- HTTP: `http://localhost:5133`
- HTTPS: `https://localhost:7069`

The HTTPS development certificate may need to be trusted on a new machine:

```powershell
dotnet dev-certs https --trust
```

## Swagger

When the application runs in the `Development` environment, Swagger UI is available at:

```text
https://localhost:7069/swagger
```

The OpenAPI JSON document is available at:

```text
https://localhost:7069/swagger/v1/swagger.json
```

Swagger is only enabled by the current application pipeline in Development.

## API endpoints

### Get all orders

```http
GET /api/orders
```

Example:

```powershell
curl.exe https://localhost:7069/api/orders
```

The response is an array of orders. A newly started application returns an empty array:

```json
[]
```

### Create an order

```http
POST /api/orders
Content-Type: application/json
```

Request body:

```json
{
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 1
    }
  ]
}
```

Example response:

```json
{
  "id": 1,
  "items": [
    {
      "productId": 1,
      "quantity": 2
    },
    {
      "productId": 2,
      "quantity": 1
    }
  ]
}
```

Example using PowerShell:

```powershell
$body = @{
  items = @(
    @{
      productId = 1
      quantity = 2
    }
  )
} | ConvertTo-Json

Invoke-RestMethod `
  -Method Post `
  -Uri "https://localhost:7069/api/orders" `
  -ContentType "application/json" `
  -Body $body
```

### Weather forecast sample

```http
GET /WeatherForecast
```

This is the default ASP.NET Core sample endpoint and is unrelated to order management.

## Postman collection

Import [`Postman Collection/OrdersAPI.postman_collection.json`](./Postman%20Collection/OrdersAPI.postman_collection.json) into Postman to use the included `GetOrders()` and `CreateOrder()` requests.

The collection targets `https://localhost:7069`. Start the API first and, if necessary, disable SSL certificate verification in Postman for the local development certificate.

## React frontend

The `Frontend` folder contains a minimal Vite + React page for testing the
Orders API in a browser. It calls `GET https://localhost:7069/api/orders`,
displays the returned orders, and includes a refresh button.

Start the API first, then start the frontend in a second terminal:

```powershell
cd .\Frontend
npm install
npm run dev
```

Open the URL printed by Vite, usually `http://localhost:5173`.

The API currently enables an `AllowAll` CORS policy. To use a different API
URL, set `VITE_API_URL` before starting the frontend:

```powershell
$env:VITE_API_URL = "http://localhost:5133/api/orders"
npm run dev
```

If the browser reports a certificate error when using HTTPS, trust the local
ASP.NET Core certificate with `dotnet dev-certs https --trust`.

## Project structure

```text
OrdersAPI/
├── Frontend/
│   ├── src/
│   │   ├── App.jsx
│   │   ├── main.jsx
│   │   └── style.css
│   ├── index.html
│   └── package.json
├── Controllers/
│   ├── OrdersController.cs
│   └── WeatherForecastController.cs
├── Models/
│   ├── CreateOrderRequest.cs
│   └── OrderItem.cs
├── Program.cs
├── OrdersAPI.csproj
└── Properties/
    └── launchSettings.json
```

## Data and current limitations

Orders are stored in a static in-memory list. They are lost whenever the application stops or restarts, and the API currently has no database, authentication, authorization, pagination, or order update/delete endpoints.

The application currently returns `200 OK` for successful order creation and retrieval. Request validation and persistence can be added as the API evolves.

## Build and test

Build the solution:

```powershell
dotnet build .\OrdersAPI.slnx
```

Run the test suite, if tests are added:

```powershell
dotnet test .\OrdersAPI.slnx
```
