# TheMealDB API Documentation

## Purpose

MealWise uses TheMealDB to let a user search for recipes and import a selected recipe into the application's local database. After import, the recipe can be edited in the Recipe Library, scheduled in the Weekly Meal Planner, and used when creating a Grocery List.

## Provider and API details

- Provider: [TheMealDB](https://www.themealdb.com/)
- API documentation: [TheMealDB API](https://www.themealdb.com/api.php)
- Base URL used by the application: `https://www.themealdb.com/api/json/v1/1/`
- Transport and response format: HTTPS and JSON
- Educational sample key: `1`

The application uses TheMealDB's public test key. The provider's API documentation describes the available endpoints and usage terms.

## Endpoints used

| Endpoint | Example request | Purpose |
|---|---|---|
| Search by meal name | `search.php?s=chicken` | Returns matching meal summaries |
| Look up a meal | `lookup.php?i=52772` | Returns full recipe details for the selected meal |

## Request and response handling

- Requests are sent through `HttpClient` over HTTPS.
- Search terms and recipe IDs are URL-encoded.
- Non-success HTTP responses are handled as API failures.
- A response with `meals: null` is treated as no matching results.
- Full meal responses include numbered ingredient and measurement properties. The service reads the pairs and skips blank ingredient slots.
- The service maps the recipe fields listed in the database-mapping section; it does not retrieve separate nutrition or allergen data.

## Application workflow

1. The user enters a search term in **Find Recipes (API)**.
2. `MealDbApiService` sends the search request and returns the matching meals.
3. The user selects a result.
4. The application requests the full meal record and displays its details.
5. The user chooses to save the recipe.
6. `RecipeImportRepository` writes the recipe and its ingredient relationships to SQL Server in a transaction.

If a recipe from TheMealDB has already been imported, the repository updates the existing record using the provider name and recipe ID instead of creating a duplicate.

## Database mapping

| TheMealDB field | MealWise storage |
|---|---|
| `idMeal` | `Recipes.SourceRecipeId` |
| Provider name | `Recipes.SourceName` |
| `strMeal` | `Recipes.RecipeName` |
| `strCategory` | `RecipeCategories.CategoryName`, referenced from `Recipes.CategoryId` |
| `strArea` | `Cuisines.CuisineName`, referenced from `Recipes.CuisineId` |
| `strInstructions` | `Recipes.Instructions` |
| `strMealThumb` | `Recipes.ImageUrl` |
| `strSource` | `Recipes.SourceUrl` |
| Ingredient and measure pairs | `Ingredients` and `RecipeIngredients.MeasureText` |

The original measurement text is retained when the amount cannot be converted safely into a numeric quantity and standard unit.

## Error handling

- Empty search terms are rejected before the request is sent.
- No matches are presented as an empty search result.
- API or network errors are shown to the user.
- Database import is transactional. If an import fails, the related database changes are rolled back.

## Attribution and limitations

TheMealDB supplies the recipe data and images. Keep the provider attribution with imported content and follow the provider's current usage terms.
