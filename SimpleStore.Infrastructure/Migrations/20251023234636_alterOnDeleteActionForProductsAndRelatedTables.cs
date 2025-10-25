using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimpleStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class alterOnDeleteActionForProductsAndRelatedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductOptionImages_ProductOptions_ProductOptionId",
                table: "ProductOptionImages");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOptions_Products_ProductId",
                table: "ProductOptions");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOptionImages_ProductOptions_ProductOptionId",
                table: "ProductOptionImages",
                column: "ProductOptionId",
                principalTable: "ProductOptions",
                principalColumn: "ProductOptionId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOptions_Products_ProductId",
                table: "ProductOptions",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "ProductId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductOptionImages_ProductOptions_ProductOptionId",
                table: "ProductOptionImages");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductOptions_Products_ProductId",
                table: "ProductOptions");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOptionImages_ProductOptions_ProductOptionId",
                table: "ProductOptionImages",
                column: "ProductOptionId",
                principalTable: "ProductOptions",
                principalColumn: "ProductOptionId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductOptions_Products_ProductId",
                table: "ProductOptions",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "ProductId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
