using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // What is already in the menu goes to the first restaurant, Da Mario.
            var daMario = new Guid("11111111-1111-1111-1111-111111111111");

            migrationBuilder.DropForeignKey(
                name: "FK_Dishes_Categories_CategoryId",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_Extras_Categories_CategoryId",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropIndex(
                name: "IX_Extras_CategoryId",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropIndex(
                name: "IX_Dishes_CategoryId",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "menu",
                table: "Extras",
                type: "uuid",
                nullable: false,
                defaultValue: daMario);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "menu",
                table: "Dishes",
                type: "uuid",
                nullable: false,
                defaultValue: daMario);

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "menu",
                table: "Categories",
                type: "uuid",
                nullable: false,
                defaultValue: daMario);

            // Only for the rows above: from now on a row without a restaurant is an error.
            foreach (var table in new[] { "Categories", "Dishes", "Extras" })
                migrationBuilder.Sql($"ALTER TABLE menu.\"{table}\" ALTER COLUMN \"TenantId\" DROP DEFAULT;");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Categories_TenantId_Id",
                schema: "menu",
                table: "Categories",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Extras_TenantId_CategoryId",
                schema: "menu",
                table: "Extras",
                columns: new[] { "TenantId", "CategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_TenantId_CategoryId",
                schema: "menu",
                table: "Dishes",
                columns: new[] { "TenantId", "CategoryId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_Categories_TenantId_CategoryId",
                schema: "menu",
                table: "Dishes",
                columns: new[] { "TenantId", "CategoryId" },
                principalSchema: "menu",
                principalTable: "Categories",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Extras_Categories_TenantId_CategoryId",
                schema: "menu",
                table: "Extras",
                columns: new[] { "TenantId", "CategoryId" },
                principalSchema: "menu",
                principalTable: "Categories",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dishes_Categories_TenantId_CategoryId",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_Extras_Categories_TenantId_CategoryId",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropIndex(
                name: "IX_Extras_TenantId_CategoryId",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropIndex(
                name: "IX_Dishes_TenantId_CategoryId",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Categories_TenantId_Id",
                schema: "menu",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "menu",
                table: "Categories");

            migrationBuilder.CreateIndex(
                name: "IX_Extras_CategoryId",
                schema: "menu",
                table: "Extras",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_CategoryId",
                schema: "menu",
                table: "Dishes",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_Categories_CategoryId",
                schema: "menu",
                table: "Dishes",
                column: "CategoryId",
                principalSchema: "menu",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Extras_Categories_CategoryId",
                schema: "menu",
                table: "Extras",
                column: "CategoryId",
                principalSchema: "menu",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
