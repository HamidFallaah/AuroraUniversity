# AuroraUniversity (Clean Architecture, .NET 9)

This is a compact implementation for the "Technical Assessment for .NET Developers".
- Clean architecture (Domain, Application, Infrastructure, API)
- SQL Server (EF Core 9) with manual mappers
- `long` IDs
- Minimal API
- xUnit tests
- Seed data

## Run
1. Open `AuroraUniversity.sln` in Visual Studio 2022 (17.10+) with .NET 9 SDK.
2. Set `AuroraUniversity.API` as startup project.
3. Update `appsettings.json` connection string if needed.
4. Run; Swagger at `/swagger`. DB will seed automatically.

## Tests
Use Test Explorer to run tests in `AuroraUniversity.Tests`.
