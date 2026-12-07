# E-Commerce Application

A full-stack E-Commerce web application built using **ASP.NET Core Web API, Entity Framework Core, SQL Server, and Angular**. The application provides a foundation for managing product categories and products through a structured backend architecture and a responsive frontend interface.

## Project Overview

The E-Commerce Application is designed to demonstrate full-stack web development using modern Microsoft and Angular technologies.

The backend follows a layered architecture with Controllers, Services, Repositories, DTOs, and Entities to maintain separation of concerns and improve maintainability.

The Angular frontend provides a user-friendly interface for navigating the application and managing categories and products.

## Technology Stack

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Repository Pattern
- Dependency Injection
- DTO Pattern

### Frontend
- Angular 20
- TypeScript
- HTML5
- CSS3
- Angular Router
- Angular HttpClient

### Testing and Development Tools
- xUnit
- Visual Studio
- Visual Studio Code
- SQL Server Express
- Swagger / OpenAPI (when enabled)
- Git and GitHub
- PowerShell

## Main Features

### 1. Home Page
- Shopping-oriented homepage.
- Navigation between Home, Categories, and Products.
- Category display cards.
- Promotional sections and shopping benefits.
- Responsive navigation and layout.

### 2. Category Management
- Create new categories.
- Retrieve all categories.
- Retrieve a category by ID.
- Update existing categories.
- Delete categories.

### 3. Product Management
- Create new products.
- Retrieve all products.
- Retrieve a product by ID.
- Update existing products.
- Delete products.

### 4. Backend Architecture
- Layered application structure.
- Repository Pattern for data access.
- Service Layer for business logic.
- DTOs for transferring data.
- Dependency Injection for managing dependencies.
- Entity Framework Core for database operations.

## Project Structure

```text
ECommerceApplication/
│
├── Backend/
│   ├── ECommerce.Api/
│   │   ├── Controllers/
│   │   ├── DTOs/
│   │   │   ├── Categories/
│   │   │   └── Products/
│   │   ├── Entities/
│   │   ├── Repositories/
│   │   │   ├── Implementations/
│   │   │   └── Interfaces/
│   │   ├── Services/
│   │   │   ├── Implementations/
│   │   │   └── Interfaces/
│   │   ├── Properties/
│   │   └── Program.cs
│   │
│   ├── ECommerce.Tests/
│   └── ECommerceApplication.sln
│
├── Frontend/
│   └── ecommerce-ui/
│       └── src/
│           └── app/
│               ├── core/
│               │   └── services/
│               ├── features/
│               │   ├── home/
│               │   ├── categories/
│               │   └── products/
│               ├── models/
│               ├── app.ts
│               ├── app.html
│               ├── app.css
│               └── app.routes.ts
│
├── Documentation/
│   ├── Database-Design.md
│   ├── Day1-Implementation.md
│   ├── ER-Diagram.md
│   └── Project-Architecture.md
│
├── .gitignore
└── README.md
```

## Application Architecture

The backend follows a layered architecture:

```text
Angular Frontend
       |
       | HTTP Requests
       v
ASP.NET Core Web API
       |
       v
Controllers
       |
       v
Service Interfaces
       |
       v
Service Implementations
       |
       v
Repository Interfaces
       |
       v
Repository Implementations
       |
       v
Entity Framework Core
       |
       v
SQL Server Database
```

### Layer Responsibilities

| Layer | Responsibility |
|---|---|
| Controllers | Handle HTTP requests and responses |
| DTOs | Transfer data between application layers and API clients |
| Services | Implement business logic |
| Repositories | Handle database access |
| Entities | Represent database-related application models |
| Entity Framework Core | Map objects to database tables and execute database operations |

## Prerequisites

Install the following tools before running the application:

- .NET 10 SDK
- Node.js and npm versions compatible with Angular 20
- Angular CLI
- SQL Server or SQL Server Express
- Visual Studio or Visual Studio Code
- Git

Verify installations:

```powershell
dotnet --version
node --version
npm --version
ng version
```

## Database Configuration

1. Open the backend project.
2. Locate `appsettings.Development.json`.
3. Configure the SQL Server connection string.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ECommerceApplicationDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Use the actual connection string key configured in `Program.cs` if it differs from `DefaultConnection`.

Apply Entity Framework Core migrations when migrations are available:

```powershell
dotnet ef database update
```

If the EF Core CLI is not installed:

```powershell
dotnet tool install --global dotnet-ef
```

## Running the Backend

Open PowerShell in the project root:

```powershell
cd D:\ECommerceApplication
```

Run the API:

```powershell
dotnet run --project Backend\ECommerce.Api
```

The API will display its listening URLs in the terminal.

If Swagger is enabled, open the Swagger URL displayed by the application and append `/swagger` if required.

## Running the Frontend

Open another terminal:

```powershell
cd D:\ECommerceApplication\Frontend\ecommerce-ui
```

Install dependencies:

```powershell
npm install
```

Start the Angular development server:

```powershell
ng serve
```

Open the application:

http://localhost:4200

Ensure the backend API is running and the frontend API service URLs point to the correct backend address.

## API Overview

The application provides REST API endpoints for category and product management.

### Category Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Retrieve all categories |
| GET | `/api/Categories/{id}` | Retrieve a category by ID |
| POST | `/api/Categories` | Create a category |
| PUT | `/api/Categories/{id}` | Update a category |
| DELETE | `/api/Categories/{id}` | Delete a category |

### Product Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Retrieve all products |
| GET | `/api/Products/{id}` | Retrieve a product by ID |
| POST | `/api/Products` | Create a product |
| PUT | `/api/Products/{id}` | Update a product |
| DELETE | `/api/Products/{id}` | Delete a product |

Refer to the API controllers and DTO classes for the exact request and response structures.

## Running Automated Tests

Run the test solution from the project root:

```powershell
dotnet test Backend\ECommerceApplication.sln
```

This command builds the solution and executes the automated tests in the test project.

## Git Commands

Clone the repository:

```powershell
git clone https://github.com/Devadharshini-2005/ECommerceApplication.git
```

Navigate into the project:

```powershell
cd ECommerceApplication
```

Check repository status:

```powershell
git status
```

Pull the latest changes:

```powershell
git pull origin main
```

Push committed changes:

```powershell
git push origin main
```

## Documentation

Detailed project documentation is maintained in the `Documentation` folder.

- **Database Design:** Database structure and design decisions.
- **ER Diagram:** Entity relationships.
- **Project Architecture:** Application layers and architecture.
- **Implementation Details:** Features and implementation information.

## Future Enhancements

Potential improvements for the application include:

- User registration and authentication.
- Role-based authorization for administrators and customers.
- Shopping cart functionality.
- Wishlist management.
- Order placement and order tracking.
- Payment gateway integration.
- Product search, filtering, and sorting.
- Product image management.
- Customer order history.
- Admin dashboard and sales reports.

## Repository

**GitHub:** https://github.com/Devadharshini-2005/ECommerceApplication

## Author

**Devadharshini S.**

GitHub: https://github.com/Devadharshini-2005

---

*This project is developed as a full-stack learning project to practice ASP.NET Core Web API, Angular, Entity Framework Core, SQL Server, application architecture, and Git version control.*
