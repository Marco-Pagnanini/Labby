using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Menu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAllergens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Allergies",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.AddColumn<string[]>(
                name: "Allergens",
                schema: "menu",
                table: "Extras",
                type: "text[]",
                nullable: true);

            migrationBuilder.AddColumn<string[]>(
                name: "Allergens",
                schema: "menu",
                table: "Dishes",
                type: "text[]",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Allergens",
                schema: "menu",
                table: "Extras");

            migrationBuilder.DropColumn(
                name: "Allergens",
                schema: "menu",
                table: "Dishes");

            migrationBuilder.AddColumn<List<string>>(
                name: "Allergies",
                schema: "menu",
                table: "Dishes",
                type: "text[]",
                nullable: false);
        }
    }
}
