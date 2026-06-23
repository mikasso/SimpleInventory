# SimpleInventory

A RESTful API for managing a product inventory, built with ASP.NET Core, PostgreSQL, and CQRS/DDD principles.

## Tech Stack

- **Runtime**: .NET 10, ASP.NET Core
- **Database**: PostgreSQL 16 (via Entity Framework Core + Npgsql)
- **Messaging**: Mediator.Net (CQRS command/query dispatch)
- **Validation**: FluentValidation
- **Testing**: xUnit, Testcontainers, WebApplicationFactory

## Setup & Run

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL)

### 1. Start PostgreSQL

```bash
docker compose up -d postgres
```

### 2. Apply migrations & seed data

```bash
dotnet run --project Inventory.API
```

The application applies EF Core migrations automatically on startup. The `Seed.sql` script contains sample products and customers for development.

### 3. Run the API

```bash
dotnet run --project Inventory.API
```

The API starts on `http://localhost:5103` by default (configured in `Properties/launchSettings.json`).

### Using Docker (full stack)

```bash
docker compose up --build
```

The API is available at `http://localhost:8080`.

## API Reference

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/products` | List all products |
| `GET` | `/api/products/{id}` | Get product by ID |
| `POST` | `/api/products` | Create a product |
| `PATCH` | `/api/products/{id}/price` | Change product price |
| `PATCH` | `/api/products/{id}` | Update product name/description |
| `POST` | `/api/products/{id}/stock-increments` | Increase stock |
| `POST` | `/api/products/{id}/stock-decrements` | Decrease stock |
| `DELETE` | `/api/products/{id}` | Soft-delete a product |

**Product schema:**

```json
{
  "name": "Laptop Pro",
  "description": "High-performance laptop with 16GB RAM",
  "price": 1299.99,
  "stock": 15
}
```

**Product DTO response:**

```json
{
  "id": "550e8400-e29b-41d4-a716-446655440001",
  "name": "Laptop Pro",
  "description": "High-performance laptop with 16GB RAM",
  "unitPrice": 1299.99,
  "stock": 15
}
```

**Stock operations:**

```json
// POST /api/products/{id}/stock-increments
{ "quantity": 10 }
```

```json
// POST /api/products/{id}/stock-decrements
{ "quantity": 5 }
```

### Orders

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/api/orders` | Create a new order |
| `GET` | `/api/orders/{id}` | Get order by ID |

**Create order request:**

```json
{
  "customerId": "650e8400-e29b-41d4-a716-446655440001",
  "products": [
    { "productId": "550e8400-e29b-41d4-a716-446655440001", "quantity": 2 }
  ]
}
```

**Order DTO response:**

```json
{
  "id": "guid",
  "baseValue": 2599.98,
  "discountValue": 0,
  "extraCosts": 0,
  "value": 2599.98,
  "discountType": "none",
  "createdAt": "2026-06-23T12:00:00Z",
  "positions": [
    {
      "product": { "id": "guid", "name": "Laptop Pro", "unitPrice": 1299.99, "stock": 13 },
      "quantity": 2
    }
  ]
}
```

## Business Logic

### Stock Management

- Products have a `Stock` property that is guarded against negative values.
- `DecreaseStock(quantity)` throws `InventoryDomainException` if the requested quantity exceeds available stock.
- `IncreaseStock(quantity)` rejects negative quantities.
- Creating an order automatically decrements stock for each product. If any product lacks sufficient stock, the entire order is rejected (HTTP 409 Conflict).
- Soft-deleted products (`IsDeleted = true`) throw on any stock operation; they are excluded from queries.

### Location-Based Extra Costs

Customers have a `Location` (USA, EU, ASIA). Order value is adjusted based on location:

- **USA**: no extra costs
- **EU**: +15% on the discounted subtotal
- **ASIA**: +5% on the discounted subtotal

### Discounts

Multiple discount types are supported and composed:

| Type | Trigger | Discount |
|------|---------|----------|
| **Volume-based** | Configurable thresholds (e.g. 5+ items = 10%, 10+ = 20%) | Percentage off base value |
| **Holidays** | Specific dates (configurable in `appsettings.json`) | 15% off base value |
| **Black Friday** | Date set in `appsettings.json` | 15% off base value |

If multiple discounts apply, the highest value is used.

### Domain Events

When a product price changes, a `ProductPriceChanged` domain event is raised. A handler recalculates all open (unprocessed) orders that contain the affected product.

## CQRS Pattern

The project follows Command Query Responsibility Segregation:

- **Write side**: `InventoryWriteContext` handles commands (`CreateProductCommand`, `CreateOrderCommand`, etc.) through Mediator.Net handlers that operate on the domain model (entities with encapsulated business logic). Domain events are dispatched before saving changes.
- **Read side**: `InventoryReadContext` is a separate EF Core context configured with `NoTracking` that serves queries (`GetAllProductsQuery`, `GetProductByIdQuery`, `GetOrderByIdQuery`). It uses dedicated read models (`ProductReadModel`, `OrderReadModel`) optimized for querying.
- **Separation**: Two databases (or schemas) can be configured independently via `WriteDb` and `ReadDb` connection strings, allowing physical read/write splitting.

## Integration Tests

Integration tests live in `Inventory.IntegrationTests/` and use:

- **Testcontainers.PostgreSql**: spins up a disposable PostgreSQL 16 container per test run
- **WebApplicationFactory**: hosts the API in-memory with the test container as the database
- **xUnit**: `IClassFixture<InventoryApiFactory>`

Tests cover:

- Creating orders for USA/EU customers (validates base value, discounts, extra costs)
- Multi-product order creation
- Stock-overflow rejection (HTTP 409)
- Non-existent customer rejection (HTTP 404)
- Empty order rejection (HTTP 409)

```bash
dotnet test Inventory.IntegrationTests
```
