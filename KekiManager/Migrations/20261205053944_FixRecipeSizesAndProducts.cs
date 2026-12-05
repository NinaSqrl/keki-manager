using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KekiManager.Migrations
{
    /// <inheritdoc />
    public partial class FixRecipeSizesAndProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeSizes_Sizes_SizeId",
                table: "RecipeSizes");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "RecipeSizes");

            migrationBuilder.AlterColumn<int>(
                name: "SizeId",
                table: "RecipeSizes",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RecipeFraction",
                table: "Products",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeSizes_Sizes_SizeId",
                table: "RecipeSizes",
                column: "SizeId",
                principalTable: "Sizes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecipeSizes_Sizes_SizeId",
                table: "RecipeSizes");

            migrationBuilder.DropColumn(
                name: "RecipeFraction",
                table: "Products");

            migrationBuilder.AlterColumn<int>(
                name: "SizeId",
                table: "RecipeSizes",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "RecipeSizes",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_RecipeSizes_Sizes_SizeId",
                table: "RecipeSizes",
                column: "SizeId",
                principalTable: "Sizes",
                principalColumn: "Id");
        }
    }
}
