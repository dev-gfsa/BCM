using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AlterBcmApplication : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BackupStrategy",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmItdrpPlanId",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmMTPDId",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "BcmRTOId",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Priorty",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PriortyGroup",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartTimeForRecovery",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SystemAvailabilityTime",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TimeRequiredforRecovery",
                schema: "UBcm",
                table: "BCM_Applications",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmItdrpPlanId",
                schema: "UBcm",
                table: "BCM_Applications",
                column: "BcmItdrpPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmMTPDId",
                table: "BCM_Applications",
                column: "BcmMTPDId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_BcmRTOId",
                schema: "UBcm",
                table: "BCM_Applications",
                column: "BcmRTOId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmMTPDId",
                schema: "UBcm",
                table: "BCM_Applications",
                column: "BcmMTPDId",
                principalTable: "BCM_BIA_MMRs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmRTOId",
                schema: "UBcm",
                table: "BCM_Applications",
                column: "BcmRTOId",
                principalTable: "BCM_BIA_MMRs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_ITDRP_Plan_BcmItdrpPlanId",
                schema: "UBcm",
                table: "BCM_Applications",
                column: "BcmItdrpPlanId",
                principalTable: "BCM_ITDRP_Plan",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmRTOId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_ITDRP_Plan_BcmItdrpPlanId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmItdrpPlanId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_BcmRTOId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BackupStrategy",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmItdrpPlanId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "BcmRTOId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "Priorty",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "PriortyGroup",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "StartTimeForRecovery",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "SystemAvailabilityTime",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "TimeRequiredforRecovery",
                table: "BCM_Applications");
        }
    }
}
