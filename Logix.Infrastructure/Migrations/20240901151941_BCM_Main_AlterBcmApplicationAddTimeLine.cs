using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Main_AlterBcmApplicationAddTimeLine : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmRTOId",
                table: "BCM_Applications");

            migrationBuilder.RenameColumn(
                name: "BcmRTOId",
                table: "BCM_Applications",
                newName: "TimeLineRTOId");

            migrationBuilder.RenameColumn(
                name: "BcmMTPDId",
                table: "BCM_Applications",
                newName: "TimeLineRPOId");

            migrationBuilder.RenameIndex(
                name: "IX_BCM_Applications_BcmRTOId",
                table: "BCM_Applications",
                newName: "IX_BCM_Applications_TimeLineRTOId");

            migrationBuilder.RenameIndex(
                name: "IX_BCM_Applications_BcmMTPDId",
                table: "BCM_Applications",
                newName: "IX_BCM_Applications_TimeLineRPOId");

            migrationBuilder.AddColumn<long>(
                name: "TimeLineMTPDId",
                table: "BCM_Applications",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Applications_TimeLineMTPDId",
                table: "BCM_Applications",
                column: "TimeLineMTPDId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineMTPDId",
                table: "BCM_Applications",
                column: "TimeLineMTPDId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineRPOId",
                table: "BCM_Applications",
                column: "TimeLineRPOId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineRTOId",
                table: "BCM_Applications",
                column: "TimeLineRTOId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineRPOId",
                table: "BCM_Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_BCM_Applications_BCM_LookupData_TimeLineRTOId",
                table: "BCM_Applications");

            migrationBuilder.DropIndex(
                name: "IX_BCM_Applications_TimeLineMTPDId",
                table: "BCM_Applications");

            migrationBuilder.DropColumn(
                name: "TimeLineMTPDId",
                table: "BCM_Applications");

            migrationBuilder.RenameColumn(
                name: "TimeLineRTOId",
                table: "BCM_Applications",
                newName: "BcmRTOId");

            migrationBuilder.RenameColumn(
                name: "TimeLineRPOId",
                table: "BCM_Applications",
                newName: "BcmMTPDId");

            migrationBuilder.RenameIndex(
                name: "IX_BCM_Applications_TimeLineRTOId",
                table: "BCM_Applications",
                newName: "IX_BCM_Applications_BcmRTOId");

            migrationBuilder.RenameIndex(
                name: "IX_BCM_Applications_TimeLineRPOId",
                table: "BCM_Applications",
                newName: "IX_BCM_Applications_BcmMTPDId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmMTPDId",
                table: "BCM_Applications",
                column: "BcmMTPDId",
                principalTable: "BCM_BIA_MMRs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_Applications_BCM_BIA_MMRs_BcmRTOId",
                table: "BCM_Applications",
                column: "BcmRTOId",
                principalTable: "BCM_BIA_MMRs",
                principalColumn: "Id");
        }
    }
}
