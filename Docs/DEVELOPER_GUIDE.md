# MealWise Developer Guide

## Technology stack

- C# / .NET 8 Windows Forms
- SQL Server LocalDB or SQL Server Express
- `Microsoft.Data.SqlClient`
- TheMealDB V1 REST API

## Repository structure

- `Forms/` — Dashboard, database status, recipe search, recipe library, meal planner, grocery list, and shared dialogs/UI helpers.
- `Data/` — SQL Server connection helper and recipe import repository.
- `Models/` — Models used to deserialize TheMealDB responses.
- `Services/` — HTTP client and TheMealDB API request handling.
- `Sql/` — Database creation, schema, sample data, verification, smoke test, and example queries.
- `Docs/` — Proposal, sprint plan, ERD, schema documentation, wireframes, API notes, and user/developer guides.
- `Program.cs` — Application entry point.
- `Forms/DatabaseControl.cs` — Database connection test page.
- `Forms/ModuleUi.cs` — Shared button and text-prompt helpers.
- `Forms/RecipeEditDialog.cs` — Recipe create/edit dialog.
- `AppSettings.cs` — Connection-string configuration.
- `MealWise.csproj` — .NET project definition and NuGet dependency.

The project uses the `MealWise` namespace and the `MealWise.Data`, `MealWise.Forms`, `MealWise.Models`, and `MealWise.Services` namespaces. The forms share small UI helpers and use a separate dialog for recipe entry.

## Local setup

1. Install Visual Studio 2022 with the .NET desktop development workload and .NET 8.
2. Install or enable SQL Server LocalDB or SQL Server Express.
3. Open `MealWise.csproj` in Visual Studio.
4. Run `Sql/00_CreateDatabase.sql`, `Sql/01_CreateTables.sql`, and `Sql/02_InsertSampleData.sql` in SSMS.
5. Run `Sql/05_VerifyDatabase.sql` to inspect the database setup.
6. Copy `appsettings.example.json` to `appsettings.json` in the project root and update the connection string, or set `CAPSTONE_CONNECTION_STRING`.
7. Restore NuGet packages, build, and run the application.

Do not run `01_CreateTables.sql` against a database that already has the MealWise tables. The script creates the schema; it is not a migration.

## Application flow

1. `MealDbApiService` sends HTTPS requests to TheMealDB and deserializes search and detail responses.
2. `MealDbSearchControl` displays search results and lets a user select a recipe.
3. `RecipeImportRepository` saves or updates the recipe and its ingredient rows in SQL Server within a transaction.
4. `RecipeLibraryControl` reads and maintains saved recipes.
5. `WeeklyMealPlannerControl` manages meal plans and planned entries.
6. `GroceryListControl` generates and maintains grocery-list items for a selected plan.

The SQL schema in `Sql/01_CreateTables.sql` is the source of truth for database objects and relationships. Update the schema, data-access code, ERD, and schema documentation together when a database change is made.

## Database access conventions

- Use `DatabaseService.CreateConnection()` to create SQL connections.
- Dispose connections, commands, readers, and transactions with `using` or `await using`.
- Pass user-provided values through SQL parameters.
- Keep related recipe import changes inside a transaction.
- Do not combine ingredient amounts unless their units are known to be compatible.

## Build and verification

Build the solution in Visual Studio 2022 with the .NET 8 SDK. Run the application against the configured SQL Server database when checking database-dependent features.

For database checks, run `Sql/05_VerifyDatabase.sql`. For a transactional create/read/update/delete and relationship check, run `Sql/06_SmokeTest.sql` against a disposable test database after setup. The smoke test rolls back the records it creates.

## Configuration

`AppSettings.GetConnectionString()` checks `CAPSTONE_CONNECTION_STRING` first and then reads `ConnectionStrings:DefaultConnection` from `appsettings.json`. Keep the real local settings file out of version control. Commit only `appsettings.example.json` with a sample LocalDB connection string.
