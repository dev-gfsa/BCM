using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBcmBiaInterRelatedActivity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BIA_InterRelatedActivities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Normal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Restart = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Remark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmProActivityId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBiaAssessmentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BIA_InterRelatedActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BIA_InterRelatedActivities_BCM_BIA_Assessments_BcmBiaAssessmentId",
                        column: x => x.BcmBiaAssessmentId,
                        principalTable: "BCM_BIA_Assessments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_InterRelatedActivities_BCM_Pro_Activities_BcmProActivityId",
                        column: x => x.BcmProActivityId,
                        principalTable: "BCM_Pro_Activities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_InterRelatedActivities_BcmBiaAssessmentId",
                table: "BCM_BIA_InterRelatedActivities",
                column: "BcmBiaAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_InterRelatedActivities_BcmProActivityId",
                table: "BCM_BIA_InterRelatedActivities",
                column: "BcmProActivityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BIA_InterRelatedActivities");
        }
    }
}
