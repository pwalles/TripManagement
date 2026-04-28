using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class addGrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Teachers_TeacherId",
                table: "Students");

            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Teachers",
                newName: "GradeName");

            migrationBuilder.RenameColumn(
                name: "TeacherId",
                table: "Students",
                newName: "GradeId");

            migrationBuilder.RenameColumn(
                name: "Grade",
                table: "Students",
                newName: "GradeName");

            migrationBuilder.RenameIndex(
                name: "IX_Students_TeacherId",
                table: "Students",
                newName: "IX_Students_GradeId");

            migrationBuilder.AddColumn<int>(
                name: "GradeId",
                table: "Teachers",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Grades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grades", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_GradeId",
                table: "Teachers",
                column: "GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Grades_GradeId",
                table: "Students",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_Grades_GradeId",
                table: "Teachers",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Grades_GradeId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_Grades_GradeId",
                table: "Teachers");

            migrationBuilder.DropTable(
                name: "Grades");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_GradeId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "GradeId",
                table: "Teachers");

            migrationBuilder.RenameColumn(
                name: "GradeName",
                table: "Teachers",
                newName: "Grade");

            migrationBuilder.RenameColumn(
                name: "GradeName",
                table: "Students",
                newName: "Grade");

            migrationBuilder.RenameColumn(
                name: "GradeId",
                table: "Students",
                newName: "TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_Students_GradeId",
                table: "Students",
                newName: "IX_Students_TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Teachers_TeacherId",
                table: "Students",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
