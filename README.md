# ECommerceApplication — Day 1

Foundation project using ASP.NET Core Web API (.NET 10), EF Core 10, SQL Server Express, Angular standalone components, and tests.

## Prerequisites
- .NET 10 SDK
- SQL Server Express (`.\SQLEXPRESS`) and SQL Server Management Studio (optional)
- Node.js compatible with the Angular version in `Frontend/ecommerce-ui/package.json`
- Angular CLI (or use `npx ng`)

## Structure
- `Backend/ECommerceApplication.sln` — .NET solution
- `Backend/ECommerce.Api` — API, entities, EF Core, migration
- `Backend/ECommerce.Tests` — unit and optional SQL connectivity tests
- `Frontend/ecommerce-ui` — Angular standalone application
- `Documentation` — ER diagram, schema and architecture notes

## Configure SQL Server
The development connection string is in `Backend/ECommerce.Api/appsettings.Development.json`.
Default:
`Server=.\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;`

Change it if your SQL Server instance differs. Do not put production secrets in source control.

## Backend
From `Backend`:
```powershell
dotnet restore
dotnet build
dotnet test
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef database update --project ECommerce.Api --startup-project ECommerce.Api
dotnet run --project ECommerce.Api
```
Open the HTTPS URL printed by `dotnet run`, then `/swagger`. The health endpoint is `/api/health`.

The SQL Server connectivity test is opt-in. Set `ECOMMERCE_TEST_SQL=true` and configure `ConnectionStrings__DefaultConnection` before running tests to execute it against a real SQL Server. Otherwise it is skipped.

## Frontend
From `Frontend/ecommerce-ui`:
```powershell
npm install
npm start
```
Open `http://localhost:4200`. Update `src/environments/environment.ts` with the API URL printed by the backend if needed.

Run tests:
```powershell
npm test -- --run
```
Build:
```powershell
npm run build
```

## Day 1 scope
Creates Users, Categories and Products tables, database constraints, EF Core migration, API health check, initial ProductService, Angular home dashboard and baseline tests. Product/category CRUD, authentication, cart, checkout, payments and inventory are intentionally left for later days.

## Migration note
The included `InitialCreate` migration is generated for the three Day 1 entities. If you change the model, create a new migration rather than editing an applied migration.
