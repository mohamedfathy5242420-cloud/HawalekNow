using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P07ManualReportReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReviewReason",
                schema: "reports",
                table: "Reports",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ReviewedAt",
                schema: "reports",
                table: "Reports",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewedBy",
                schema: "reports",
                table: "Reports",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reports_Review",
                schema: "reports",
                table: "Reports",
                sql: "([Status]=1 AND [ReviewedBy] IS NULL AND [ReviewReason] IS NULL AND [ReviewedAt] IS NULL) OR ([Status] IN (2,3,4) AND [ReviewedBy] IS NOT NULL AND [ReviewedAt] IS NOT NULL AND [ReviewReason] IS NOT NULL AND LEN(LTRIM(RTRIM([ReviewReason]))) BETWEEN 1 AND 1000)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Reports_Review",
                schema: "reports",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ReviewReason",
                schema: "reports",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ReviewedAt",
                schema: "reports",
                table: "Reports");

            migrationBuilder.DropColumn(
                name: "ReviewedBy",
                schema: "reports",
                table: "Reports");
        }
    }
}
