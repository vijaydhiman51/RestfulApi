# RestfulApi

RestfulApi is a small, well-structured ASP.NET API for managing products. It combines minimal APIs and controllers, includes rich OpenAPI metadata, and ships with a simple launch page plus Scalar UI for exploration.

**Highlights**
- ASP.NET API with both minimal endpoints and controller-based endpoints.
- In-memory product store for fast local development.
- OpenAPI JSON at `/openapi/v1.json`.
- Interactive documentation via Scalar at `/scalar/v1`.
- Launch page at `/` with quick links.

**Tech Stack**
- .NET 10 (target framework: `net10.0`)
- `Microsoft.AspNetCore.OpenApi`
- `Scalar.AspNetCore`

**Getting Started**
1. `dotnet restore`
2. `dotnet run`
3. Open `http://localhost:<port>/` for the launch page.

**Base URL**
Use the development URL printed by `dotnet run`. All API routes are rooted at `/api/v1`.

**Endpoints**
- `GET /api/v1/products`
- `GET /api/v1/products/{id}`
- `POST /api/v1/products`
- `PUT /api/v1/products/{id}`
- `PATCH /api/v1/products/{id}`
- `DELETE /api/v1/products/{id}`
- `GET /api/v1/products/{productId}/reviews`

**Pagination and Sorting**
`GET /api/v1/products` supports query parameters:
- `page` (default 1)
- `pageSize` (default 20, max 100)
- `category` (optional)
- `sort` (id, name, price, createdAt, stock)
- `order` (asc or desc)

**Example Requests**
```bash
curl "http://localhost:<port>/api/v1/products?page=1&pageSize=10&sort=price&order=desc"
```

```bash
curl "http://localhost:<port>/api/v1/products/1"
```

```bash
curl -X POST "http://localhost:<port>/api/v1/products" \
  -H "Content-Type: application/json" \
  -d "{\"name\":\"USB-C Hub\",\"description\":\"7-in-1 hub\",\"price\":59.99,\"stock\":50,\"category\":\"Accessories\"}"
```

```bash
curl -X PATCH "http://localhost:<port>/api/v1/products/1" \
  -H "Content-Type: application/json" \
  -d "{\"price\":649.00,\"stock\":90}"
```

**Response Shapes**
Product:
```json
{
  "id": 1,
  "name": "Smartphone",
  "description": "6.5-inch OLED, 128GB storage",
  "price": 699.00,
  "stock": 120,
  "category": "Electronics",
  "createdAt": "2026-02-03T12:00:00Z",
  "updatedAt": null
}
```

Paged response:
```json
{
  "data": [ /* products */ ],
  "pagination": {
    "page": 1,
    "pageSize": 20,
    "totalPages": 1,
    "totalCount": 6,
    "hasNext": false,
    "hasPrevious": false
  }
}
```

**Validation and Errors**
Validation errors return `ValidationProblemDetails` with a `400` status. Missing resources return `ProblemDetails` with `404`.

**Notes**
This project uses an in-memory list as its data store. Data resets on restart.
