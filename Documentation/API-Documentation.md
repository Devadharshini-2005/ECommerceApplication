# API Documentation

## 1. Overview

The E-Commerce backend is developed using ASP.NET Core Web API.

It exposes REST API endpoints for managing product categories and products.

The frontend communicates with these endpoints using Angular HTTP services.

## 2. Base URL

The backend URL is determined when the API starts.

Example:

```text
https://localhost:<configured-port>
```

Replace the placeholder with the actual HTTPS URL displayed by the backend terminal.

## 3. Category APIs

Base route:

```text
/api/Categories
```

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Retrieve all categories |
| GET | `/api/Categories/{id}` | Retrieve a category by ID |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete a category |

### GET All Categories

Retrieves the available categories.

```http
GET /api/Categories
```

### GET Category by ID

Retrieves a particular category using its ID.

```http
GET /api/Categories/{id}
```

### POST Create Category

Creates a new category.

```http
POST /api/Categories
Content-Type: application/json
```

Use the properties defined in `CategoryCreateDto` for the request body.

### PUT Update Category

Updates an existing category.

```http
PUT /api/Categories/{id}
Content-Type: application/json
```

Use the properties defined in `CategoryUpdateDto`.

### DELETE Category

Deletes a category using its ID.

```http
DELETE /api/Categories/{id}
```

## 4. Product APIs

Base route:

```text
/api/Products
```

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Retrieve all products |
| GET | `/api/Products/{id}` | Retrieve a product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |

### GET All Products

```http
GET /api/Products
```

Retrieves the available products.

### GET Product by ID

```http
GET /api/Products/{id}
```

Retrieves a particular product using its ID.

### POST Create Product

```http
POST /api/Products
Content-Type: application/json
```

Use the properties defined in `ProductCreateDto` for the request body.

### PUT Update Product

```http
PUT /api/Products/{id}
Content-Type: application/json
```

Use the properties defined in `ProductUpdateDto`.

### DELETE Product

```http
DELETE /api/Products/{id}
```

Deletes a product using its ID.

## 5. DTO Reference

The backend uses separate DTOs for creating, updating, and returning category and product data.

| Resource | Create DTO | Update DTO | Response DTO |
|---|---|---|---|
| Category | CategoryCreateDto | CategoryUpdateDto | CategoryResponseDto |
| Product | ProductCreateDto | ProductUpdateDto | ProductResponseDto |

Refer to the corresponding DTO source files for the exact property names, data types, and validation requirements.

## 6. Testing APIs

API endpoints can be tested using:

- Swagger UI, when enabled.
- Postman.
- Other HTTP client tools.

Verify the actual route attributes and response codes in the controllers before using this document as an exact API contract.
