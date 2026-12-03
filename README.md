# MealWise

MealWise is a Windows desktop application for saving recipes, planning meals for the week, and preparing grocery lists. It is built with C# Windows Forms on .NET 8, stores application data in SQL Server, and uses TheMealDB for recipe search and details.

## Team

Austin and Donovon developed the application together as a school project. 

## Features

- Search TheMealDB by recipe name and view recipe details, ingredients, measurements, instructions, category, cuisine, and image.
- Import a recipe and its ingredients into the local database.
- Add, edit, search, sort, and delete saved recipes.
- Create weekly meal plans and schedule recipes by date and meal type.
- Generate a grocery list from a meal plan, edit its items, and mark items as purchased.
- Test the SQL Server connection from the Dashboard or Database page.
- Create and verify the database with the included SQL scripts.

## Technology

- C# and .NET 8
- Windows Forms
- SQL Server LocalDB or SQL Server Express
- `Microsoft.Data.SqlClient`
- TheMealDB REST API

## Requirements

- Windows 10 or Windows 11
- Visual Studio 2022 with the .NET desktop development workload.
- SQL Server LocalDB or SQL Server Express
- Internet access for recipe search

## Set up the database

1. Open SQL Server Management Studio (SSMS) and connect to your SQL Server instance.
2. Run the scripts in this order:
   - `Sql/00_CreateDatabase.sql`
   - `Sql/01_CreateTables.sql`
   - `Sql/02_InsertSampleData.sql`
   - `Sql/05_VerifyDatabase.sql`
3. Run `Sql/06_SmokeTest.sql` after setup. It checks create, read, and updates relationship operations inside a transaction, then rolls back its test records.
4. `Sql/03_Data_Change_Examples.sql` and `Sql/04_Complex_Select_Queries.sql` contain additional data-change examples and reporting queries.

## Configure and run the application

1. Extract the `MealWise-Capstone` folder.
2. Open `MealWise.sln` in VS.
3. Check that Explorer shows `AppSettings.cs` and the `Data`, `Forms`, `Models`, and `Services` folders.
4. Restore NuGet packages, select Build → Rebuild Solution, and press F5.
5 Use the Dashboard to test the database connection.

## Repository layout

MealWise-Capstone/
├── Data/                 # SQL Server access and recipe import
├── Docs/                 # Proposal, design, guides, planning, and reflection
├── Forms/                # Windows Forms screens and shared UI components
├── Models/               # TheMealDB response models
├── Services/             # TheMealDB API client
├── Sql/                  # Database setup, sample data, and SQL examples
├── AppSettings.cs        # Connection-string configuration
├── Program.cs            # Application entry point
├── MealWise.sln          # Visual Studio solution
├── MealWise.csproj       # .NET project definition
└── README.md

## Database design

The database contains 15 related tables. Recipes, ingredients, meal plans, and grocery lists hold the main application data. Separate lookup and relationship tables store categories, cuisines, meal types, measurement units, and dietary tags.

The SQL schema is in `Sql/01_CreateTables.sql`. The table reference and relationship diagram are in `Docs/DATABASE_SCHEMA.md` and `Docs/ERD.md`. `Docs/3NF_AND_SCHEMA.md` explains the normalization decisions. Dietary-restriction tables are included in the database.

## Project documents

| Document | Contents |
|---|---|
| `Docs/PROJECT_PROPOSAL.md` | Problem, users, scope, features, and technology |
| `Docs/SPRINT_PLAN.md` | Planned schedule and checkpoints |
| `Docs/WORK_SPLIT.md` | Team contribution summary |
| `Docs/PROJECT_TRACKING.md` | Milestone schedule and project status |
| `Docs/WIREFRAMES.md` | Main screens and workflows |
| `Docs/API_DOCUMENTATION.md` | TheMealDB requests, data mapping, and error handling |
| `Docs/ERD.md` | Entity relationship diagram |
| `Docs/DATABASE_SCHEMA.md` | Table and column reference |
| `Docs/3NF_AND_SCHEMA.md` | Normalization and integrity decisions |
| `Docs/USER_GUIDE.md` | Application setup and usage |
| `Docs/DEVELOPER_GUIDE.md` | Project structure and development notes |
| `Docs/FINAL_REFLECTION_AUSTIN.md` | Groups individual reflections 
| `Docs/SUBMISSION_CHECKLIST.md` | Contents and verification status for the submission |

## Known limitations

- MealWise does not calculate nutrition information.
- The current interface does not include dietary-tag management.
- Ingredient quantities may remain as source text when they cannot be converted reliably to a numeric amount and standard unit.

## Recipe data and attribution

TheMealDB supplies the recipe names, instructions, ingredients, measurements, and images shown in the API search screen.
