# MealWise Wireframes

These low-fidelity layouts show the main screens and the intended flow between them. The implementation may differ in spacing and styling, but the controls and user tasks should remain recognizable.

## 1. Dashboard

```text
+----------------------------------------------------------------+
| MEALWISE                                                       |
+----------------------+-----------------------------------------+
| Dashboard            | Plan your week                          |
| Find Recipes (API)   |                                         |
| Recipe Library       | [Database connection status] [Test]    |
| Weekly Meal Planner  |                                         |
| Grocery List         | [Saved recipes] [Planned meals]         |
| Database             | [Recent activity / quick actions]        |
+----------------------+-----------------------------------------+
```

## 2. Find Recipes (API)

```text
+----------------------------------------------------------------+
| Search recipes: [ chicken / pasta / salmon             ] [Search]|
+----------------------+-----------------------------------------+
| Search results       | Selected recipe                         |
| - Recipe title       | Recipe name                             |
| - Recipe title       | Category / cuisine                      |
| - Recipe title       | [Recipe image]                          |
|                      | Ingredients and measures               |
|                      | Cooking instructions                    |
|                      | [Save to recipe library]                |
+----------------------+-----------------------------------------+
| Recipe information provided by TheMealDB                       |
+----------------------------------------------------------------+
```

## 3. Recipe Library

```text
+----------------------------------------------------------------+
| Recipe Library                                                 |
| Search: [                         ]                            |
+----------------------------------------------------------------+
| Saved recipes                                                  |
| Recipe name       Category       Cuisine       Date added      |
| ------------------------------------------------------------   |
| Recipe row                                                     |
| Recipe row                                                     |
| Recipe row                                                     |
+----------------------------------------------------------------+
| [Add recipe] [Edit selected] [Delete selected]                 |
+----------------------------------------------------------------+
```

## 4. Weekly Meal Planner

```text
+----------------------------------------------------------------+
| Weekly Meal Planner                                             |
| Plan: [Select plan v] [New plan] [Rename] [Delete]              |
+----------------------------------------------------------------+
| Meal date [Date] Meal type [v] Recipe [v] Servings [2] [Add]    |
| Date       Meal type     Recipe                 Servings        |
| Monday     Breakfast     [Select recipe v]      [2]             |
| Monday     Lunch         [Select recipe v]      [2]             |
| Monday     Dinner        [Select recipe v]      [2]             |
| Tuesday    Breakfast     [Select recipe v]      [2]             |
| ...                                                            |
+----------------------------------------------------------------+
| [Add entry] [Update selected] [Remove selected]                |
+----------------------------------------------------------------+
```

## 5. Grocery List

```text
+----------------------------------------------------------------+
| Grocery List                                                   |
| Meal plan: [Select plan v] [Generate / refresh list]            |
+----------------------------------------------------------------+
| Purchased   Ingredient          Amount / unit                   |
| [ ]         Ingredient           Measure                         |
| [x]         Ingredient           Measure                         |
| [ ]         Ingredient           Measure                         |
+----------------------------------------------------------------+
| [Add item] [Edit selected] [Delete selected]                    |
+----------------------------------------------------------------+
```

## 6. Database

```text
+----------------------------------------------------------------+
| Database                                                       |
| Test the configured SQL Server connection used by MealWise.   |
|                                                                |
| [Test database connection]                                     |
|                                                                |
| Status: Connected / Connection failed                           |
+----------------------------------------------------------------+
```

The Database page tests the configured connection and displays the database name returned by SQL Server.
