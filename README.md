# Keki Manager

Sales, recipes and costing manager for my home bakery, Keki by Nina.

Built with C#, ASP.NET Core (Blazor), Entity Framework Core and SQLite. Work in progress.

## Database model

```mermaid
erDiagram
  Recipe ||--o{ RecipeSize : "has sizes"
  RecipeSize ||--o{ RecipeItem : "contains"
  Ingredients |o--o{ RecipeItem : "used in"
  Category ||--o{ Ingredients : "groups"
  Ingredients ||--o{ IngredientPrice : "has prices"
  RecipeSize |o--o{ RecipeItem : "sub-recipe"
  LaborRate |o--o{ RecipeSize : "labor cost"
  RecipeSize |o--o{ Product : "sold as"
  Size ||--o{ RecipeSize : "used by"
  Customer |o--o{ Order : "places"
  Order ||--o{ OrderItem : "contains"
  Product ||--o{ OrderItem : "appears in"
  Ingredients {
    int Id PK
    string Name
    int CategoryId FK
    string Unit
  }
  IngredientPrice {
    int Id PK
    string Ingredient FK
    string Supplier
    DateTime Date
    decimal PackagePrice
    decimal PackageSize
  }
  Category{
    int Id PK
    string Name
  }
  LaborRate {
    int Id PK
    string Role
    decimal HourlyRate
  }
  Recipe {
    int Id PK
    string Name
    string Notes
  }
  RecipeSize {
    int Id PK
    int RecipeId FK
    int SizeId FK
    int Portions
    decimal LaborHours
    int LaborRateId FK
  }
  Size{
    int Id PK 
    string Name
  }
  RecipeItem {
    int Id PK
    int RecipeSizeId FK
    int IngredientId FK
    int SubRecipeSizeId FK
    decimal Quantity
  }
  Product {
    int Id PK
    string Name
    int RecipeSizeId FK
    decimal Price
    bool Active
    decimal RecipeFraction
  }
  Customer {
    int Id PK
    string Name
    string Phone
    string Notes
  }
  Order {
    int Id PK
    datetime Date
    int CustomerId FK
    string Notes
  }
  OrderItem {
    int Id PK
    int OrderId FK
    int ProductId FK
    int Quantity
    decimal UnitPrice
  }
```

- **Costing:** each recipe has several sizes (e.g. 14 cm, 20 cm). Each size lists its ingredients or sub-recipes (e.g. a genoise) and the labor hours needed.
- **Sales:** customers place orders, and each order contains one or more products.
- **Products** connect both sides: a recipe in a given size, with its selling price.
