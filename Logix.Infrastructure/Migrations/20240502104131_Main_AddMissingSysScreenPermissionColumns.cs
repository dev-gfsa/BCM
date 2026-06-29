using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class Main_AddMissingSysScreenPermissionColumns : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "SCREEN_APPROVAL",
                table: "Sys_Screen_Permission",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SCREEN_EXPORT",
                table: "Sys_Screen_Permission",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SCREEN_IMPORT",
                table: "Sys_Screen_Permission",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SCREEN_REJECT",
                table: "Sys_Screen_Permission",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SCREEN_View",
                table: "Sys_Screen_Permission",
                type: "bit",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SCREEN_APPROVAL",
                table: "Sys_Screen_Permission");

            migrationBuilder.DropColumn(
                name: "SCREEN_EXPORT",
                table: "Sys_Screen_Permission");

            migrationBuilder.DropColumn(
                name: "SCREEN_IMPORT",
                table: "Sys_Screen_Permission");

            migrationBuilder.DropColumn(
                name: "SCREEN_REJECT",
                table: "Sys_Screen_Permission");

            migrationBuilder.DropColumn(
                name: "SCREEN_View",
                table: "Sys_Screen_Permission");
        }
    }
}
