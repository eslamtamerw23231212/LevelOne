using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LevelOne.Migrations
{
    /// <inheritdoc />
    public partial class C : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Employee_EmployeeId",
                table: "Departments");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employee_EmployeeId",
                table: "Departments",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Employee_EmployeeId",
                table: "Departments");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Employee_EmployeeId",
                table: "Departments",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
