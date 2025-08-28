using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LevelOne.Migrations
{
    /// <inheritdoc />
    public partial class R1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DepName",
                table: "Departments",
                newName: "Serial");

            migrationBuilder.RenameColumn(
                name: "DeptId",
                table: "Departments",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Serial",
                table: "Departments",
                newName: "DepName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Departments",
                newName: "DeptId");
        }
    }
}
