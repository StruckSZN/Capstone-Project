# Final Reflection

The main focus on MealWise was the SQL Server database and the recipe search and import workflow. I wrote the database creation and table scripts, the sample data, and the verification queries, and I set up the connection from the app to LocalDB. The finished schema has 15 related tables covering recipes, ingredients, meal plans, grocery lists, and lookup data.

We also built the TheMealDB integration. The search screen pulls up matching recipes, loads the full details for whichever one you pick, and saves the recipe and its ingredients to SQL Server. That last part mattered a lot, because the Recipe Library, Weekly Meal Planner, and Grocery List all read from the same saved recipe and ingredient records.

Some of the hardest bugs had nothing to do with the database. They came from Windows Forms. The page title and content panels were overlapping because of how I had docked the controls. The recipe screen also crashed when I set the split container's divider position before it had reached its final size. I fixed the first problem by giving the title and page content their own rows, and the second by adjusting the splitter after the container resized.

Testing the whole app caught things I never would have noticed on a single screen. We checked the LocalDB connection, ran the schema verification and SQL smoke-test scripts, searched for recipes, imported one, and tried out the operations in the library, planner, and grocery list. Watching one saved recipe travel through all of those features helped me finally understand how the database relationships fit together.

If I kept working on MealWise, I'd start with automated tests for the data-access layer and better handling for ingredient quantities that come in as free-form text. I'd also build screens for managing the dietary-restriction tables that are already sitting in the database.