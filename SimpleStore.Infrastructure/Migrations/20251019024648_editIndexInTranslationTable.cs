using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimpleStore.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class editIndexInTranslationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Translations_EntityType_EntityId_FieldName",
                table: "Translations");

            migrationBuilder.AlterColumn<string>(
                name: "LanguageCode",
                table: "Translations",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Translations_LanguageCode_EntityType_EntityId_FieldName",
                table: "Translations",
                columns: new[] { "LanguageCode", "EntityType", "EntityId", "FieldName" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Translations_LanguageCode_EntityType_EntityId_FieldName",
                table: "Translations");

            migrationBuilder.AlterColumn<string>(
                name: "LanguageCode",
                table: "Translations",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Translations_EntityType_EntityId_FieldName",
                table: "Translations",
                columns: new[] { "EntityType", "EntityId", "FieldName" },
                unique: true);
        }
    }
}
