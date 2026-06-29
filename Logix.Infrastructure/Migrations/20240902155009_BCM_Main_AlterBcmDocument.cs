using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AlterBcmDocument : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DateApproved",
                table: "BCM_Documents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DateReviewed",
                table: "BCM_Documents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "Status",
                table: "BCM_Documents",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Version",
                table: "BCM_Documents",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateApproved",
                table: "BCM_Documents");

            migrationBuilder.DropColumn(
                name: "DateReviewed",
                table: "BCM_Documents");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "BCM_Documents");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "BCM_Documents");
        }
    }
}
