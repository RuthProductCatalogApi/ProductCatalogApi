# ProductCatalogApi

## How to Run

```bash
dotnet run --project ProductCatalogApi
```

The API will start on the port shown in the terminal after running the project.

---

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/products/{id}` | Get product (cache-first) |
| POST | `/api/products` | Create product + invalidate cache |
| PUT | `/api/products/{id}` | Update product + invalidate cache |
| DELETE | `/api/cache/{id}` | Manually invalidate cache for a product |

---

## Example Request Flow

### 1. Create a product (POST) — with manual ID
```
POST /api/products
Content-Type: application/json

{
  "id": 1,
  "name": "Laptop",
  "price": 999.99
}
```
Response: `201 Created`

---

### 1b. Create a product (POST) — auto-generated ID
```
POST /api/products
Content-Type: application/json

{
  "name": "Laptop",
  "price": 999.99
}
```
Response: `201 Created` — ID is assigned automatically by the server

---

### 2. Get the product — Cache Miss (first time)
```
GET /api/products/1
```
- Product is **not** in cache
- Fetched from Repository (Dictionary)
- Saved to cache for next time

Response:
```json
{
  "id": 1,
  "name": "Laptop",
  "price": 999.99
}
```

---

### 3. Get the product — Cache Hit (second time)
```
GET /api/products/1
```
- Product **is** in cache
- Returned directly from cache, Repository is not called

Response:
```json
{
  "id": 1,
  "name": "Laptop",
  "price": 999.99
}
```

---

### 4. Update the product (PUT) — Cache Invalidation
```
PUT /api/products/1
Content-Type: application/json

{
  "name": "Gaming Laptop",
  "price": 1299.99
}
```
- Cache entry for product 1 is **removed automatically**
- Next GET will fetch fresh data from Repository

Response: `204 No Content`

---

### 5. Get the updated product — Cache Miss (after invalidation)
```
GET /api/products/1
```
- Cache was invalidated, fetched fresh from Repository
- Updated product is returned and saved to cache again

Response:
```json
{
  "id": 1,
  "name": "Gaming Laptop",
  "price": 1299.99
}
```

---

### 6. Manual Cache Invalidation (DELETE)
```
DELETE /api/cache/1
```
- Manually removes the cache entry for product 1
- Next GET will fetch fresh data from Repository

Response: `204 No Content`

---

## Validation Rules

| Field | Rule |
|-------|------|
| `name` | Required, minimum 1 character |
| `price` | Must be greater than 0 |

Invalid requests return `400 Bad Request` automatically.

---

## Error Responses

| Status | When |
|--------|------|
| `400 Bad Request` | Invalid input or ID mismatch |
| `404 Not Found` | Product does not exist |
| `409 Conflict` | Product with same ID already exists |

---

## Cache Hit / Miss Demo Summary

| Step | Action | Cache Result |
|------|--------|-------------|
| 1 | POST /api/products | Cache cleared for id |
| 2 | GET /api/products/1 (first) | ❌ Cache Miss → fetched from Repository |
| 3 | GET /api/products/1 (second) | ✅ Cache Hit → returned from cache |
| 4 | PUT /api/products/1 | Cache invalidated automatically |
| 5 | GET /api/products/1 (after update) | ❌ Cache Miss → fetched fresh from Repository |
| 6 | DELETE /api/cache/1 | Cache invalidated manually |
| 7 | GET /api/products/1 (after manual invalidation) | ❌ Cache Miss → fetched fresh from Repository |
