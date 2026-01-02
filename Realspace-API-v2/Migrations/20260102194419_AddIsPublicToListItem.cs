using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Realspace_API_v2.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPublicToListItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_public",
                table: "list_items",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_public",
                table: "list_items");
        }
    }
}
