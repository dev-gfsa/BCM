using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AlterBcmVendor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssociationYear",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmEmployeeId",
                table: "BCM_Vendors",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPerson",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailAddress",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MobileNo",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNo",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostalAddress",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductOffering",
                table: "BCM_Vendors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Vendors_BcmEmployeeId",
                table: "BCM_Vendors",
                column: "BcmEmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Vendors_BCM_Employees_BcmEmployeeId",
                table: "BCM_Vendors",
                column: "BcmEmployeeId",
                principalTable: "BCM_Employees",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Vendors_BCM_Employees_BcmEmployeeId",
                table: "BCM_Vendors");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Vendors_BcmEmployeeId",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "AssociationYear",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "BcmEmployeeId",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "ContactPerson",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "Designation",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "EmailAddress",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "MobileNo",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "PhoneNo",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "PostalAddress",
                table: "BCM_Vendors");

            migrationBuilder.DropColumn(
                name: "ProductOffering",
                table: "BCM_Vendors");
        }
    }
}
