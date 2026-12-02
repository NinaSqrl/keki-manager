using Microsoft.EntityFrameworkCore;

namespace KekiManager.Data;

public class KekiDbContext : DbContext
{
    public KekiDbContext(DbContextOptions<KekiDbContext> options) : base(options) { }

    public DbSet<Ingredients> Ingredients => Set<Ingredients>();
    public DbSet<IngredientPrice> IngredientPrices => Set<IngredientPrice>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Size> Sizes => Set<Size>();
    public DbSet<LaborRate> LaborRates => Set<LaborRate>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeSize> RecipeSizes => Set<RecipeSize>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // A recipe size owns its items: deleting the size deletes its items
        modelBuilder.Entity<RecipeItem>()
            .HasOne(i => i.RecipeSize)
            .WithMany(s => s.Items)
            .HasForeignKey(i => i.RecipeSizeId)
            .OnDelete(DeleteBehavior.Cascade);

        // A recipe item can point to another recipe size (sub-recipe, e.g. genoise)
        modelBuilder.Entity<RecipeItem>()
            .HasOne(i => i.SubRecipeSize)
            .WithMany()
            .HasForeignKey(i => i.SubRecipeSizeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Don't allow deleting an ingredient that is used in a recipe
        modelBuilder.Entity<RecipeItem>()
            .HasOne(i => i.Ingredient)
            .WithMany()
            .HasForeignKey(i => i.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        // Don't allow deleting a product that appears in past orders
        modelBuilder.Entity<OrderItem>()
            .HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
