using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AlterBiaAssessment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "BIACategoryId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BIAClassId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BIAStateId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BIAStatesId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmDepartmentId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmEmployeeId",
                table: "BCM_BIA_Assessments",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastReviewDate",
                table: "BCM_BIA_Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NextReview",
                table: "BCM_BIA_Assessments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BcmDepartmentId",
                table: "BCM_BIA_Assessments",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BcmEmployeeId",
                table: "BCM_BIA_Assessments",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BIACategoryId",
                table: "BCM_BIA_Assessments",
                column: "BIACategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BIAClassId",
                table: "BCM_BIA_Assessments",
                column: "BIAClassId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Assessments_BIAStateId",
                table: "BCM_BIA_Assessments",
                column: "BIAStateId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_Departments_BcmDepartmentId",
                table: "BCM_BIA_Assessments",
                column: "BcmDepartmentId",
                principalTable: "BCM_Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_Employees_BcmEmployeeId",
                table: "BCM_BIA_Assessments",
                column: "BcmEmployeeId",
                principalTable: "BCM_Employees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIACategoryId",
                table: "BCM_BIA_Assessments",
                column: "BIACategoryId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIAClassId",
                table: "BCM_BIA_Assessments",
                column: "BIAClassId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIAStateId",
                table: "BCM_BIA_Assessments",
                column: "BIAStateId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_Departments_BcmDepartmentId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_Employees_BcmEmployeeId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIACategoryId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIAClassId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_Assessments_BCM_LookupData_BIAStateId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_Assessments_BcmDepartmentId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_Assessments_BcmEmployeeId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_Assessments_BIACategoryId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_Assessments_BIAClassId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_Assessments_BIAStateId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BIACategoryId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BIAClassId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BIAStateId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BIAStatesId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BcmDepartmentId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "BcmEmployeeId",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "LastReviewDate",
                table: "BCM_BIA_Assessments");

            migrationBuilder.DropColumn(
                name: "NextReview",
                table: "BCM_BIA_Assessments");
        }
    }
}
