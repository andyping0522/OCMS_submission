# Dealer Stock API (FastEndpoints)

A FastEndpoints Web API for multiple dealers to manage car stocks with dealer-level isolation.

## Car entity

- `make` (string)
- `model` (string)
- `year` (int)
- `stockLevel` (int)

## Run

```bash
dotnet run --project DealerStockApi
```

Default DB file path: `bin/Debug/net10.0/data/dealer-stock.db` (configurable in `appsettings.json`).

## Authentication

1. Register dealer

```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "dealer1",
  "password": "secret123"
}
```

2. Login and get JWT

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "dealer1",
  "password": "secret123"
}
```

Response:

```json
{
  "accessToken": "<jwt>"
}
```

Use token in header:

`Authorization: Bearer <jwt>`

## Car operations

1. Add car

```http
POST /api/cars
Authorization: Bearer <jwt>
Content-Type: application/json

{
  "make": "Toyota",
  "model": "Corolla",
  "year": 2022,
  "stockLevel": 10
}
```

2. Remove car

```http
DELETE /api/cars/{carId}
Authorization: Bearer <jwt>
```

3. Get car

```http
GET /api/cars/{carId}
Authorization: Bearer <jwt>
```

4. List cars and stock levels

```http
GET /api/cars
Authorization: Bearer <jwt>
```

5. Update stock level

```http
PUT /api/cars/{carId}/stock
Authorization: Bearer <jwt>
Content-Type: application/json

{
  "carId": 1,
  "stockLevel": 30
}
```

6. Search by make and model

```http
GET /api/cars/search?make=toyota&model=cor
Authorization: Bearer <jwt>
```