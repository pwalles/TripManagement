using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class RemoveGradeName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GradeName",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Teacher_GradeName",
                table: "Persons");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GradeName",
                table: "Persons",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Teacher_GradeName",
                table: "Persons",
                type: "text",
                nullable: true);
        }
    }
}
