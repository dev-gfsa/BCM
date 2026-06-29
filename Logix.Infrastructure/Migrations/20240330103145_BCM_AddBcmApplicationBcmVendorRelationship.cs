using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmApplicationBcmVendorRelationship : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BcmVendorId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmVendorId",
                table: "BCM_Applications",
                column: "BcmVendorId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_Vendors_BcmVendorId",
                table: "BCM_Applications",
                column: "BcmVendorId",
                principalTable: "BCM_Vendors",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_Vendors_BcmVendorId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmVendorId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmVendorId",
                table: "BCM_Applications");
        }
    }
}
