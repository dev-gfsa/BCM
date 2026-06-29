using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpPlanReviewer : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_PlanReviewers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmBcpPlanId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_PlanReviewers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanReviewers_BCM_BCP_Plans_BcmBcpPlanId",
                        column: x => x.BcmBcpPlanId,
                        principalTable: "BCM_BCP_Plans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanReviewers_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanReviewers_BcmBcpPlanId",
                table: "BCM_BCP_PlanReviewers",
                column: "BcmBcpPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanReviewers_BcmEmployeeId",
                table: "BCM_BCP_PlanReviewers",
                column: "BcmEmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_PlanReviewers");
        }
    }
}
