# MealWise Project Proposal

## Project overview

MealWise is a Windows desktop application developed in C# using Windows Forms and SQL Server. The application allows users to find recipes, save their favorites, plan meals for the week, and put together grocery lists.

## Problem statement

Planning meals for the week can take some time. Recipes need to be found, ingredients need to be tracked, and meals need to be organized by day. Grocery shopping also becomes harder when ingredients are spread across different recipes.
MealWise was developed to make this process easier by allowing users to manage recipes, weekly meal plans, and grocery lists through a single desktop application.

## Intended users

MealWise is designed for individuals or households that want a simple way to keep track of recipes, plan meals throughout the week, and organize their grocery shopping.

## Project goals

Develop a Windows desktop application with navigation between the main features.

Build a SQL Server database with at least eight related tables, including primary keys, foreign keys, and referential integrity. Document the database design and its normalization through 3NF.

Implement CRUD functionality for recipes, meal plans, and grocery lists.

Allow users to search and sort recipes, with input validation where needed.

Connect to an external recipe API so users can search for recipes, view their details, and save them to the local database.

Provide the SQL scripts, ERD, database documentation, wireframes, user guide, and developer guide.

Use GitHub to manage the source code and coordinate project work.

## Main features

Search for recipes using TheMealDB.

View recipe information, including ingredients, measurements, instructions, category, and cuisine.

Import recipes and their ingredients into the local database.

Add, edit, delete, search, and sort recipes in the recipe library.

Create weekly meal plans and assign recipes to specific dates and meal types.

Generate grocery lists from planned meals and make changes to those lists.

Test the database connection from the Dashboard or Database page.

## External API

MealWise uses TheMealDB V1 REST API. The search endpoint finds recipes by name, and the lookup endpoint returns the full details for a selected recipe. 

## Database overview

The database contains 15 tables: `AppUsers`, `DietaryRestrictions`, `UserDietaryRestrictions`, `MealTypes`, `RecipeCategories`, `Cuisines`, `Ingredients`, `MeasurementUnits`, `Recipes`, `RecipeIngredients`, `RecipeDietaryRestrictions`, `MealPlans`, `MealPlanEntries`, `GroceryLists`, and `GroceryListItems`. The table definitions are in `../Sql/01_CreateTables.sql`. The ERD and normalization notes are in `ERD.md` and `3NF_AND_SCHEMA.md`.

## Technology

- C# and .NET 8 Windows Forms
- SQL Server LocalDB or SQL Server Express
- `Microsoft.Data.SqlClient`
- TheMealDB V1 API
- GitHub

## Project team

The project was completed by Austin Carter and Donovan.

## Acceptance criteria

The project is considered complete when the application builds successfully and its main features work as intended. The database must contain at least eight related tables, and the SQL scripts must demonstrate data operations and reporting queries.

Recipe searching and importing through TheMealDB must also work. The accompanying documentation should explain how to use the application, how the database is structured, and how the project is set up.

## Scope and limitations

MealWise is currently designed for Windows and uses a local SQL Server database. It does not include cloud synchronization, user account authentication, automatic nutrition analysis, or mobile access.
