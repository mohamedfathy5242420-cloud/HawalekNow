using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P05ProductModeration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HiddenReason",
                schema: "catalog",
                table: "Products",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsHidden",
                schema: "catalog",
                table: "Products",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_Visibility",
                schema: "catalog",
                table: "Products",
                sql: "([IsHidden] = 0 AND [HiddenReason] IS NULL) OR ([IsHidden] = 1 AND [HiddenReason] IS NOT NULL AND LEN(LTRIM(RTRIM([HiddenReason]))) > 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_Visibility",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "HiddenReason",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "IsHidden",
                schema: "catalog",
                table: "Products");
        }
    }
}
