using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AlterBcmDepartmentBcmLocationRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "BCM_Departments",
                newName: "BcmLocationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Departments_BcmLocationId",
                table: "BCM_Departments",
                column: "BcmLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Departments_BCM_Locations_BcmLocationId",
                table: "BCM_Departments",
                column: "BcmLocationId",
                principalTable: "BCM_Locations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Departments_BCM_Locations_BcmLocationId",
                table: "BCM_Departments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Departments_BcmLocationId",
                table: "BCM_Departments");

            migrationBuilder.RenameColumn(
                name: "BcmLocationId",
                table: "BCM_Departments",
                newName: "LocationId");
        }
    }
}
