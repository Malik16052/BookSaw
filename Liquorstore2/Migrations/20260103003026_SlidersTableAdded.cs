using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Liquorstore2.Migrations
{
    /// <inheritdoc />
    public partial class SlidersTableAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Slider_Bottles_BottleId",
                table: "Slider");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Slider",
                table: "Slider");

            migrationBuilder.RenameTable(
                name: "Slider",
                newName: "Sliders");

            migrationBuilder.RenameIndex(
                name: "IX_Slider_BottleId",
                table: "Sliders",
                newName: "IX_Sliders_BottleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Sliders",
                table: "Sliders",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sliders_Bottles_BottleId",
                table: "Sliders",
                column: "BottleId",
                principalTable: "Bottles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sliders_Bottles_BottleId",
                table: "Sliders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Sliders",
                table: "Sliders");

            migrationBuilder.RenameTable(
                name: "Sliders",
                newName: "Slider");

            migrationBuilder.RenameIndex(
                name: "IX_Sliders_BottleId",
                table: "Slider",
                newName: "IX_Slider_BottleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Slider",
                table: "Slider",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Slider_Bottles_BottleId",
                table: "Slider",
                column: "BottleId",
                principalTable: "Bottles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
