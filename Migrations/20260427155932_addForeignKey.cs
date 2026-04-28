using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class addForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Class",
                table: "Teachers",
                newName: "Grade");

            migrationBuilder.RenameColumn(
                name: "Class",
                table: "Students",
                newName: "Grade");

            migrationBuilder.AddColumn<int>(
                name: "TeacherId",
                table: "Students",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Students_TeacherId",
                table: "Students",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Teachers_TeacherId",
                table: "Students",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Teachers_TeacherId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_TeacherId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Teachers",
                newName: "Class");

            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Students",
                newName: "Class");
        }
    }
}
