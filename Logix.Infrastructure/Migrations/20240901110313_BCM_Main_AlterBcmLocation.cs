using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AlterBcmLocation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.RenameTable(
            //    name: "BCM_Teams",
            //    schema: "UBcm",
            //    newName: "BCM_Teams");

            migrationBuilder.AddColumn<string>(
                name: "DrivingDirectionMap",
                table: "BCM_Locations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationCoordinate",
                table: "BCM_Locations",
                type: "nvarchar(max)",
                nullable: true);

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DrivingDirectionMap",
                table: "BCM_Locations");

            migrationBuilder.DropColumn(
                name: "LocationCoordinate",
                table: "BCM_Locations");

        }
    }
}
