using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P08AnalyticsCapture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "analytics");

            migrationBuilder.CreateTable(
                name: "Events",
                schema: "analytics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ActorKey = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: false, collation: "Latin1_General_100_BIN2"),
                    Anonymous = table.Column<bool>(type: "bit", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    TargetKind = table.Column<int>(type: "int", nullable: false),
                    TargetId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Counted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                    table.CheckConstraint("CK_Analytics_Kind", "[Kind] BETWEEN 1 AND 7");
                    table.CheckConstraint("CK_Analytics_Target", "([TargetKind]=1 AND [Kind] IN (1,2,4,5,6)) OR ([TargetKind]=2 AND [Kind] IN (3,4,5,7))");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Events_ActorKey_RequestId",
                schema: "analytics",
                table: "Events",
                columns: new[] { "ActorKey", "RequestId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt",
                schema: "analytics",
                table: "Events",
                columns: new[] { "ActorKey", "TargetKind", "TargetId", "Kind", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Events_StoreId_TargetKind_TargetId_Kind_Counted",
                schema: "analytics",
                table: "Events",
                columns: new[] { "StoreId", "TargetKind", "TargetId", "Kind", "Counted" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Events",
                schema: "analytics");
        }
    }
}
