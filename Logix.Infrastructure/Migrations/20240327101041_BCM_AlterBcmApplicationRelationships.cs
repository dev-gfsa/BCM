using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AlterBcmApplicationRelationships : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_Applications_ParentId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_Contacts_BcmContactId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_Departments_BcmDepartmentId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_Vendors_BcmVendorId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmContactId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmDepartmentId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmVendorId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_ParentId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmContactId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmDepartmentId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmVendorId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "BCM_Applications");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BcmContactId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmDepartmentId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmVendorId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "ParentId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmContactId",
                table: "BCM_Applications",
                column: "BcmContactId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmDepartmentId",
                table: "BCM_Applications",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmVendorId",
                table: "BCM_Applications",
                column: "BcmVendorId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_ParentId",
                table: "BCM_Applications",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_Applications_ParentId",
                table: "BCM_Applications",
                column: "ParentId",
                principalTable: "BCM_Applications",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_Contacts_BcmContactId",
                table: "BCM_Applications",
                column: "BcmContactId",
                principalTable: "BCM_Contacts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_Departments_BcmDepartmentId",
                table: "BCM_Applications",
                column: "BcmDepartmentId",
                principalTable: "BCM_Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_Vendors_BcmVendorId",
                table: "BCM_Applications",
                column: "BcmVendorId",
                principalTable: "BCM_Vendors",
                principalColumn: "Id");
        }
    }
}
