using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P05ProductListings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "AK_Products_Id_StoreId",
                schema: "catalog",
                table: "Products",
                columns: new[] { "Id", "StoreId" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Branches_Id_StoreId",
                schema: "merchants",
                table: "Branches",
                columns: new[] { "Id", "StoreId" });

            migrationBuilder.CreateTable(
                name: "ProductListings",
                schema: "catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StoreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BranchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Availability = table.Column<int>(type: "int", nullable: false),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductListings", x => x.Id);
                    // Both opaque references must identify the same store; no cross-module entities.
                    table.ForeignKey(
                        name: "FK_ProductListings_Branches_BranchId_StoreId",
                        columns: x => new { x.BranchId, x.StoreId },
                        principalSchema: "merchants",
                        principalTable: "Branches",
                        principalColumns: new[] { "Id", "StoreId" },
                        onDelete: ReferentialAction.NoAction);
                    table.CheckConstraint("CK_ProductListings_Availability", "[Availability] IN (1,2,3)");
                    table.CheckConstraint("CK_ProductListings_Price", "[Price] >= 0");
                    table.ForeignKey(
                        name: "FK_ProductListings_Products_ProductId_StoreId",
                        columns: x => new { x.ProductId, x.StoreId },
                        principalSchema: "catalog",
                        principalTable: "Products",
                        principalColumns: new[] { "Id", "StoreId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProductListings_BranchId_StoreId",
                schema: "catalog",
                table: "ProductListings",
                columns: new[] { "BranchId", "StoreId" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductListings_ProductId_BranchId",
                schema: "catalog",
                table: "ProductListings",
                columns: new[] { "ProductId", "BranchId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductListings_ProductId_StoreId",
                schema: "catalog",
                table: "ProductListings",
                columns: new[] { "ProductId", "StoreId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductListings",
                schema: "catalog");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Products_Id_StoreId",
                schema: "catalog",
                table: "Products");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Branches_Id_StoreId",
                schema: "merchants",
                table: "Branches");
        }
    }
}
