# Project Architecture

Angular standalone UI calls ASP.NET Core controllers over HTTP. Controllers/services use EF Core DbContext, which connects to SQL Server.

- **Entities**: persistence model classes.
- **DbContext**: EF Core unit-of-work and table mapping.
- **Services**: application/business logic.
- **Interfaces**: service contracts and DI abstraction.
- **Controllers**: HTTP boundary.
- **Tests**: in-memory tests are isolated; SQL connectivity test is opt-in.
