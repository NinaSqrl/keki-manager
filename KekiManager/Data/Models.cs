using System.ComponentModel.DataAnnotations.Schema;

namespace KekiManager.Data;

// An ingredient or supply you buy (also packaging: boxes, bases, toppers)
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Ingredients> Ingredients { get; set; } = new();
}



public class Ingredients
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public string Unit { get; set; } = "kg";      // "kg" or "unit"
    public List<IngredientPrice> Prices { get; set; } = new();
}

public class IngredientPrice
{
    public int Id { get; set; }
    public int IngredientId { get; set; }
    public Ingredients? Ingredient { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string? Supplier { get; set; }
    public decimal PackagePrice { get; set; }
    public decimal PackageSize { get; set; }

    [NotMapped]
    public decimal CostPerUnit => PackageSize > 0 ? PackagePrice / PackageSize : 0;
}

// Hourly rate for your work (e.g. Head pastry chef, Assistant)
public class LaborRate
{
    public int Id { get; set; }
    public string Role { get; set; } = "";
    public decimal HourlyRate { get; set; }
}
public class Size
{
    public int Id { get; set; }
    public string Name { get; set; } = "";   // e.g. "14cm", "20cm", "24x24", "XXL"
    public List<RecipeSize> RecipeSizes { get; set; } = new();
}
// A recipe, e.g. "Cheesecake NY"
public class Recipe
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Notes { get; set; }
    public List<RecipeSize> Sizes { get; set; } = new();
}

// One size of a recipe, e.g. "20cm", with its own quantities
public class RecipeSize
{
    public int Id { get; set; }
    public int RecipeId { get; set; }
    public Recipe? Recipe { get; set; }
    public int SizeId { get; set; }
    public Size? Size { get; set; }
    public int Portions { get; set; }
    public decimal LaborHours { get; set; }
    public int? LaborRateId { get; set; }
    public LaborRate? LaborRate { get; set; }
    public List<RecipeItem> Items { get; set; } = new();
}

// One line of a recipe size: an ingredient OR another recipe (e.g. a genoise)
public class RecipeItem
{
    public int Id { get; set; }
    public int RecipeSizeId { get; set; }
    public RecipeSize? RecipeSize { get; set; }

    public int? IngredientId { get; set; }
    public Ingredients? Ingredient { get; set; }

    public int? SubRecipeSizeId { get; set; }
    public RecipeSize? SubRecipeSize { get; set; }

    public decimal Quantity { get; set; }         // kg or units, or number of sub-recipes
}

// Something you sell: a recipe in a given size, with its published price
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int? RecipeSizeId { get; set; }
    public RecipeSize? RecipeSize { get; set; }
    public decimal RecipeFraction { get; set; } = 1;   // 1 = whole, 0.25 = quarter
    public decimal Price { get; set; }
    public bool Active { get; set; } = true;
}

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Phone { get; set; }
    public string? Notes { get; set; }
    public List<Order> Orders { get; set; } = new();
}

public class Order
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string? Notes { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    [NotMapped]
    public decimal Total => Items.Sum(i => i.Quantity * i.UnitPrice);
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }        // price at the moment of the sale
}
