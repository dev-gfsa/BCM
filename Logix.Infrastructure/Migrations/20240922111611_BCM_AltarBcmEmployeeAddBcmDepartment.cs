using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AltarBcmEmployeeAddBcmDepartment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BcmDepartmentId",
                table: "BCM_Employees",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Employees_BcmDepartmentId",
                table: "BCM_Employees",
                column: "BcmDepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Employees_BCM_Departments_BcmDepartmentId",
                table: "BCM_Employees",
                column: "BcmDepartmentId",
                principalTable: "BCM_Departments",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Employees_BCM_Departments_BcmDepartmentId",
                table: "BCM_Employees");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Employees_BcmDepartmentId",
                table: "BCM_Employees");

            migrationBuilder.DropColumn(
                name: "BcmDepartmentId",
                table: "BCM_Employees");
        }
    }
}
