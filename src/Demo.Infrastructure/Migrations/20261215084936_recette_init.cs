using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class recette_init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "recette",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    plat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recette_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instruction = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recette", x => x.id);
                    table.ForeignKey(
                        name: "FK_recette_ingredient_recette_id",
                        column: x => x.recette_id,
                        principalTable: "ingredient",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recette_plat_plat_id",
                        column: x => x.plat_id,
                        principalTable: "plat",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_recette_plat_id",
                table: "recette",
                column: "plat_id");

            migrationBuilder.CreateIndex(
                name: "IX_recette_recette_id",
                table: "recette",
                column: "recette_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "recette");
        }
    }
}
