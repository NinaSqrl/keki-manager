.bail on

DROP TABLE IF EXISTS stg_categories;
.import --csv import/categories.csv stg_categories

DROP TABLE IF EXISTS stg_ingredients;
.import --csv import/ingredients.csv stg_ingredients

DROP TABLE IF EXISTS stg_sizes;
.import --csv import/sizes.csv stg_sizes

DROP TABLE IF EXISTS stg_recipes;
.import --csv import/recipes.csv stg_recipes

DROP TABLE IF EXISTS stg_recipe_sizes;
.import --csv import/recipe_sizes.csv stg_recipe_sizes

DROP TABLE IF EXISTS stg_recipe_items;
.import --csv import/recipe_items.csv stg_recipe_items

-- clean main tables so the script can run more than once
DELETE FROM RecipeItems;
DELETE FROM RecipeSizes;
DELETE FROM Recipes;
DELETE FROM Ingredients;
DELETE FROM Sizes;
DELETE FROM Categories;

--insert data into the main tables from the staging tables

INSERT INTO Sizes(Name)
SELECT name FROM stg_sizes;

INSERT INTO Categories(Name)
SELECT name FROM stg_categories;

INSERT INTO Ingredients (Name, CategoryId, Unit)
SELECT s.name, c.Id, s.unit
FROM stg_ingredients s
JOIN Categories c ON c.Name = s.category;

INSERT INTO Recipes (Name, Notes)
SELECT name, notes FROM stg_recipes;

INSERT INTO RecipeSizes (RecipeId, SizeId, Portions, LaborHours)
SELECT r.Id, s.Id, rs.portions, rs.labor_hours
FROM stg_recipe_sizes rs
JOIN Recipes r ON r.Name = rs.recipe
JOIN Sizes s ON s.Name = rs.size;


-- Las filas de ingredientes:
INSERT INTO RecipeItems (RecipeSizeId, IngredientId, Quantity)
SELECT rs.Id, i.Id, ri.quantity
FROM stg_recipe_items ri
JOIN Recipes r ON r.Name = ri.recipe
JOIN Sizes s ON s.Name = ri.size
JOIN RecipeSizes rs ON rs.RecipeId = r.Id AND rs.SizeId = s.Id
JOIN Ingredients i ON i.Name = ri.ingredient
WHERE ri.ingredient <> '';

--Las filas de subrecetas:
INSERT INTO RecipeItems (RecipeSizeId, SubRecipeSizeId, Quantity)
SELECT rs.Id, srs.Id, ri.quantity
FROM stg_recipe_items ri
JOIN Recipes r ON r.Name = ri.recipe
JOIN Sizes s ON s.Name = ri.size
JOIN RecipeSizes rs ON rs.RecipeId = r.Id AND rs.SizeId = s.Id
JOIN Recipes sr ON sr.Name = ri.sub_recipe
JOIN Sizes ss ON ss.Name = ri.sub_recipe_size
JOIN RecipeSizes srs ON srs.RecipeId = sr.Id AND srs.SizeId = ss.Id
WHERE ri.sub_recipe <> '';

--drop tables stg
DROP TABLE stg_categories;
DROP TABLE stg_ingredients;
DROP TABLE stg_sizes;
DROP TABLE stg_recipes;
DROP TABLE stg_recipe_sizes;
DROP TABLE stg_recipe_items;