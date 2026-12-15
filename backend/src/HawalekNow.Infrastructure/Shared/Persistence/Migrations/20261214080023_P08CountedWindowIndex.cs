using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P08CountedWindowIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt",
                schema: "analytics",
                table: "Events");

            migrationBuilder.CreateIndex(
                name: "IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt",
                schema: "analytics",
                table: "Events",
                columns: new[] { "ActorKey", "TargetKind", "TargetId", "Kind", "OccurredAt" },
                filter: "[Counted] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt",
                schema: "analytics",
                table: "Events");

            migrationBuilder.CreateIndex(
                name: "IX_Events_ActorKey_TargetKind_TargetId_Kind_OccurredAt",
                schema: "analytics",
                table: "Events",
                columns: new[] { "ActorKey", "TargetKind", "TargetId", "Kind", "OccurredAt" });
        }
    }
}
