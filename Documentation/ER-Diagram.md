# Day 1 ER Diagram

```mermaid
erDiagram
    CATEGORIES ||--o{ PRODUCTS : contains
    CATEGORIES {
        int CategoryId PK
        string CategoryName UK
        string Description
    }
    PRODUCTS {
        int ProductId PK
        string ProductName
        decimal Price
        int StockQuantity
        bool IsActive
        int CategoryId FK
    }
    USERS {
        int UserId PK
        string FullName
        string Email UK
        string PasswordHash
        string Role
        datetime CreatedAt
    }
```

Users is independent on Day 1. Cart, orders and payments are planned for later days.
