using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AltarBcmBiaMMR : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "TimeLineId",
                table: "BCM_BIA_MMRs",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_MMRs_TimeLineId",
                table: "BCM_BIA_MMRs",
                column: "TimeLineId");

            migrationBuilder.AddForeignKey(
                name: "FK_BCM_BIA_MMRs_BCM_LookupData_TimeLineId",
                table: "BCM_BIA_MMRs",
                column: "TimeLineId",
                principalTable: "BCM_LookupData",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BCM_BIA_MMRs_BCM_LookupData_TimeLineId",
                table: "BCM_BIA_MMRs");

            migrationBuilder.DropIndex(
                name: "IX_BCM_BIA_MMRs_TimeLineId",
                table: "BCM_BIA_MMRs");

            migrationBuilder.DropColumn(
                name: "TimeLineId",
                table: "BCM_BIA_MMRs");
        }
    }
}
