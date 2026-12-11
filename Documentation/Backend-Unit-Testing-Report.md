# Backend Unit Testing Report

## Scope

The backend test project and corresponding API implementation were reviewed before adding tests. Existing valid tests were preserved and extended where coverage was incomplete. New tests use xUnit, Moq, EF Core InMemory for ordinary repository/model checks, and SQLite in-memory for transaction-dependent order tests.

## Existing test files inspected

The existing test project included coverage for authentication, account/auth controllers and repository/service behavior, categories, products, health, database connection, DbContext, and seeding. Existing product search tests and controller tests were retained. Existing CartService tests were reviewed against the current implementation and preserved while adding adjacent coverage.

## Existing tests verified or updated

- `AuthControllerTests.cs`, `AuthRepositoryTests.cs`, `AuthServiceTests.cs`, and `AccountControllerTests.cs`
- `CategoriesControllerTests.cs`, `CategoryRepositoryTests.cs`, and `CategoryServiceTests.cs`
- `ProductsControllerTests.cs`, `ProductRepositoryTests.cs`, and `ProductServiceTests.cs`
- `DbContextTests.cs` was expanded with current DbSets and model metadata assertions.
- `DbSeederTests.cs`, `DatabaseConnectionTests.cs`, and `HealthControllerTests.cs`
- `CartServiceTests.cs` was reviewed and retained with current method signatures and stock/availability rules.

## New test files created

- `Backend/ECommerce.Tests/InventoryServiceTests.cs`
- `Backend/ECommerce.Tests/DashboardTests.cs`
- `Backend/ECommerce.Tests/OrderServiceTests.cs`
- `Backend/ECommerce.Tests/CartControllerTests.cs`
- `Backend/ECommerce.Tests/OrdersControllerTests.cs`
- `Backend/ECommerce.Tests/CartOrderRepositoryTests.cs`
- `Backend/ECommerce.Tests/DtoValidationTests.cs`

## New coverage added

### Authentication

Existing tests cover registration, login, password hashing/verification, JWT-related behavior, invalid credentials, duplicate email handling, roles, and controller outcomes. No production authentication changes were required.

### Categories and products

Existing service, repository, and controller coverage includes CRUD, invalid identifiers, duplicate/not-found behavior, validation, active state, stock/price handling, and product search filtering, sorting, pagination, and empty results.

### Cart

Coverage includes empty and populated cart mapping, totals, cart creation, new item addition, existing quantity accumulation, inactive/missing product handling, stock validation, quantity updates, removal, controller responses, repository navigation loading, and persistence.

### Orders and payments

SQLite-backed tests cover checkout transactions, server-side price calculation, subtotal/shipping/total calculation, order item snapshots, stock deduction, cart clearing, payment success/pending states, transaction references, empty carts, inactive products, insufficient stock, order history/details ownership, cancellation, stock restoration, refunds, and invalid cancellation states.

### Inventory

Coverage includes StockIn, StockOut, positive and negative adjustments, zero and incorrectly signed quantities, inactive/missing products, negative-stock prevention, movement creation, stock-after values, notes, mapping, and history retrieval.

### Dashboard

Coverage includes product/category/customer/order aggregates, active products, pending orders, low-stock boundary behavior, successful-payment revenue, empty database values, service forwarding, and controller response mapping.

### Database and entity configuration

Coverage verifies current DbSets, primary model metadata, unique cart and payment indexes, and selected relationship delete behaviors. EF Core InMemory tests do not prove SQL Server migrations, check-constraint enforcement, SQL Server transaction semantics, collation, or production connection behavior.

## Test execution results

Commands executed:

```powershell
dotnet test .\Backend\ECommerce.Tests\ECommerce.Tests.csproj --no-restore
dotnet build .\Backend\ECommerce.Api\ECommerce.Api.csproj --no-restore
dotnet test .\Backend\ECommerce.Tests\ECommerce.Tests.csproj --no-restore --collect:"XPlat Code Coverage" --results-directory .\Backend\ECommerce.Tests\TestResults\FinalCoverage
```

Final test result:

- Total: **177**
- Passed: **177**
- Failed: **0**
- Skipped: **0**
- Final test run duration: approximately **15.8 seconds**

Build result:

- `ECommerce.Api.csproj`: **Succeeded**
- Production code changes made for this testing pass: **None**

The test project emits warning `NU1903` because transitive package `SQLitePCLRaw.lib.e_sqlite3` version 2.1.11 is reported with a high-severity vulnerability. This should be reviewed as a dependency-maintenance item; it was not suppressed.

## Code coverage

Coverlet was already configured through `coverlet.collector`, so no project configuration change was needed. The final Cobertura file is:

`Backend/ECommerce.Tests/TestResults/FinalCoverage/ee47f610-dd61-4334-9922-523e35112ad3/coverage.cobertura.xml`

Aggregate metrics from that report:

- Lines covered: **1,448 / 3,739**
- Line coverage: **38.72%**
- Branch coverage: **77.47%**

The line percentage is aggregate coverage for the API assembly and should not be interpreted as complete coverage of every production path. Existing HTML coverage artifacts were present, but no ReportGenerator command was required to produce the Cobertura metrics.

## Remaining gaps and recommended integration tests

1. Run a SQL Server integration suite against a disposable or dedicated test database to verify migrations, SQL Server check constraints, unique constraints, foreign-key behavior, delete behavior, transactions, decimal precision, and query translation.
2. Add end-to-end HTTP tests using a test host to exercise authentication middleware, authorization policies, model-validation filters, routing, serialization, and status-code behavior together. Direct controller calls do not execute the full ASP.NET Core filter pipeline.
3. Add integration tests for `DbSeeder` against a relational provider because EF Core InMemory cannot execute the unconditional migration path.
4. Add payment-provider integration/contract tests if the application later uses an external gateway. Current payment tests verify the implemented simulated payment state behavior only.
5. Review the low aggregate line coverage and use the Cobertura file to prioritize uncovered API branches, especially startup/configuration and less frequently used error paths.
6. Review the `SQLitePCLRaw.lib.e_sqlite3` vulnerability warning and update the dependency chain when a compatible patched version is available.
7. Consider adding explicit service-level validation for unsupported inventory movement types. DTO validation rejects invalid values, but direct service callers should be evaluated separately if they can bypass ASP.NET model validation.

## Files modified or created in this pass

- `Backend/ECommerce.Tests/ECommerce.Tests.csproj` — SQLite provider reference for transaction-capable tests.
- `Backend/ECommerce.Tests/DbContextTests.cs` — expanded DbSets and model metadata tests.
- `Backend/ECommerce.Tests/InventoryServiceTests.cs`
- `Backend/ECommerce.Tests/DashboardTests.cs`
- `Backend/ECommerce.Tests/OrderServiceTests.cs`
- `Backend/ECommerce.Tests/CartControllerTests.cs`
- `Backend/ECommerce.Tests/OrdersControllerTests.cs`
- `Backend/ECommerce.Tests/CartOrderRepositoryTests.cs`
- `Backend/ECommerce.Tests/DtoValidationTests.cs`
- `Documentation/Backend-Unit-Testing-Report.md`
