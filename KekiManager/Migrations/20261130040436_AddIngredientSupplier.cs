using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KekiManager.Migrations
{
    /// <inheritdoc />
    public partial class AddIngredientSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Supplier",
                table: "Ingredients",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Supplier",
                table: "Ingredients");
        }
    }
}
