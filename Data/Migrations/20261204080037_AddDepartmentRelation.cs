using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SDCoursesAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDepartmentRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentStID",
                table: "Courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    stID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.stID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Courses_DepartmentStID",
                table: "Courses",
                column: "DepartmentStID");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Departments_DepartmentStID",
                table: "Courses",
                column: "DepartmentStID",
                principalTable: "Departments",
                principalColumn: "stID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Departments_DepartmentStID",
                table: "Courses");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Courses_DepartmentStID",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "DepartmentStID",
                table: "Courses");
        }
    }
}
