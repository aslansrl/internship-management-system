using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskBoard.Web.Migrations
{
    public partial class AddTaskVersion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "TaskItems",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Version",
                table: "TaskItems");
        }
    }
}
