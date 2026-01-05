using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Liquorstore2.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sliders_Bottles_BottleId",
                table: "Sliders");

            migrationBuilder.DropIndex(
                name: "IX_Sliders_BottleId",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "BottleId",
                table: "Sliders");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "Sliders",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Sliders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Sliders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Sliders");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "Sliders");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Sliders",
                newName: "Title");

            migrationBuilder.AddColumn<int>(
                name: "BottleId",
                table: "Sliders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Sliders_BottleId",
                table: "Sliders",
                column: "BottleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sliders_Bottles_BottleId",
                table: "Sliders",
                column: "BottleId",
                principalTable: "Bottles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
