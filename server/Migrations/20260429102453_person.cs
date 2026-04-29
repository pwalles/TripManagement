using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TripManagement.Migrations
{
    /// <inheritdoc />
    public partial class person : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_Grades_GradeId",
                table: "Teachers");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teachers",
                table: "Teachers");

            migrationBuilder.RenameTable(
                name: "Teachers",
                newName: "Persons");

            migrationBuilder.RenameIndex(
                name: "IX_Teachers_IdentityNumber",
                table: "Persons",
                newName: "IX_Persons_IdentityNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Teachers_GradeId",
                table: "Persons",
                newName: "IX_Persons_GradeId");

            migrationBuilder.AlterColumn<string>(
                name: "GradeName",
                table: "Persons",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<int>(
                name: "GradeId",
                table: "Persons",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Persons",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Teacher_GradeId",
                table: "Persons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Teacher_GradeName",
                table: "Persons",
                type: "text",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Persons",
                table: "Persons",
                column: "Id");

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "ו1" },
                    { 2, "ו2" },
                    { 3, "ו3" },
                    { 4, "ו4" },
                    { 5, "ו5" },
                    { 6, "ו6" },
                    { 7, "ו7" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Persons_Teacher_GradeId",
                table: "Persons",
                column: "Teacher_GradeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Grades_GradeId",
                table: "Persons",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Persons_Grades_Teacher_GradeId",
                table: "Persons",
                column: "Teacher_GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Grades_GradeId",
                table: "Persons");

            migrationBuilder.DropForeignKey(
                name: "FK_Persons_Grades_Teacher_GradeId",
                table: "Persons");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Persons",
                table: "Persons");

            migrationBuilder.DropIndex(
                name: "IX_Persons_Teacher_GradeId",
                table: "Persons");

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Teacher_GradeId",
                table: "Persons");

            migrationBuilder.DropColumn(
                name: "Teacher_GradeName",
                table: "Persons");

            migrationBuilder.RenameTable(
                name: "Persons",
                newName: "Teachers");

            migrationBuilder.RenameIndex(
                name: "IX_Persons_IdentityNumber",
                table: "Teachers",
                newName: "IX_Teachers_IdentityNumber");

            migrationBuilder.RenameIndex(
                name: "IX_Persons_GradeId",
                table: "Teachers",
                newName: "IX_Teachers_GradeId");

            migrationBuilder.AlterColumn<string>(
                name: "GradeName",
                table: "Teachers",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GradeId",
                table: "Teachers",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teachers",
                table: "Teachers",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    GradeId = table.Column<int>(type: "integer", nullable: false),
                    GradeName = table.Column<string>(type: "text", nullable: false),
                    IdentityNumber = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Students_Grades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_GradeId",
                table: "Students",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_IdentityNumber",
                table: "Students",
                column: "IdentityNumber",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_Grades_GradeId",
                table: "Teachers",
                column: "GradeId",
                principalTable: "Grades",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
