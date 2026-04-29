using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class idUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Teachers_IdentityNumber",
                table: "Teachers",
                column: "IdentityNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_IdentityNumber",
                table: "Students",
                column: "IdentityNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Teachers_IdentityNumber",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Students_IdentityNumber",
                table: "Students");
        }
    }
}
