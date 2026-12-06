# Database Design — Day 1

## Tables
- **Users**: user identity, unique email, password hash, role and creation timestamp.
- **Categories**: unique category name and optional description.
- **Products**: product details and a required CategoryId foreign key.

## Normalization
- **1NF**: columns store atomic values; no repeating groups.
- **2NF**: each table uses a single-column primary key, so non-key columns depend on the whole key.
- **3NF**: category details are stored in Categories, not duplicated in Products; Products stores only CategoryId.

## Constraints
- Users.Email unique and required.
- Users.Role limited to Customer or Admin.
- Categories.CategoryName unique and required.
- Products.Price and StockQuantity cannot be negative.
- Products.CategoryId references Categories.CategoryId; delete behavior is RESTRICT.

## SQL Server schema
The EF Core migration in `Backend/ECommerce.Api/Migrations` is the source of truth. Apply it with `dotnet ef database update`.
