using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentityNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "Teachers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "IdentityNumber",
                table: "Students",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "IdentityNumber",
                table: "Students");
        }
    }
}
