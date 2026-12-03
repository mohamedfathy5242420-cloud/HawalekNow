using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P05ProductTrash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "DeletedAt",
                schema: "catalog",
                table: "Products",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletedBy",
                schema: "catalog",
                table: "Products",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletionGeneration",
                schema: "catalog",
                table: "Products",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PurgeAt",
                schema: "catalog",
                table: "Products",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ScheduledPurgeJobId",
                schema: "catalog",
                table: "Products",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_PurgeAt",
                schema: "catalog",
                table: "Products",
                column: "PurgeAt",
                filter: "[DeletedAt] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_Trash",
                schema: "catalog",
                table: "Products",
                sql: "([DeletedAt] IS NULL AND [PurgeAt] IS NULL AND [DeletionGeneration] IS NULL AND [DeletedBy] IS NULL AND [ScheduledPurgeJobId] IS NULL) OR ([DeletedAt] IS NOT NULL AND [PurgeAt] IS NOT NULL AND [PurgeAt] = DATEADD(day,30,[DeletedAt]) AND [DeletionGeneration] IS NOT NULL AND [DeletionGeneration] <> '00000000-0000-0000-0000-000000000000' AND [DeletedBy] IS NOT NULL AND [DeletedBy] <> '00000000-0000-0000-0000-000000000000' AND ([ScheduledPurgeJobId] IS NULL OR LEN(LTRIM(RTRIM([ScheduledPurgeJobId]))) > 0))");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_PurgeAt",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_Trash",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "DeletionGeneration",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PurgeAt",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ScheduledPurgeJobId",
                schema: "catalog",
                table: "Products");
        }
    }
}
