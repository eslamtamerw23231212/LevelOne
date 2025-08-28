using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LevelOne.Migrations
{
    /// <inheritdoc />
    public partial class P2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name02 = table.Column<string>(type: "varchar", nullable: false),
                    DateofCreation = table.Column<DateOnly>(type: "date", nullable: false),
                    DepName = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.DeptId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
