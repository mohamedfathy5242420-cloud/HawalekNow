using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P07ReportNotificationOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "notifications");

            migrationBuilder.CreateTable(
                name: "ReportNotifications",
                schema: "notifications",
                columns: table => new
                {
                    ReportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MerchantUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TargetKind = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    SmtpAcceptedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SuppressedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportNotifications", x => x.ReportId);
                    table.CheckConstraint("CK_ReportNotifications_Outcome", "[SmtpAcceptedAt] IS NULL OR [SuppressedAt] IS NULL");
                    table.CheckConstraint("CK_ReportNotifications_TargetKind", "[TargetKind] IN ('Product','PickupPoint')");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReportNotifications_MessageId",
                schema: "notifications",
                table: "ReportNotifications",
                column: "MessageId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReportNotifications",
                schema: "notifications");
        }
    }
}
