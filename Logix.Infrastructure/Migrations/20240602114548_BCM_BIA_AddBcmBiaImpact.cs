using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BIA_AddBcmBiaImpact : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BIA_Impacts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmBiaImpactCriteriaId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBiaImpactPeriodId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBiaPeriodImpactId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBiaAssessmentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BIA_Impacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Impacts_BCM_BIA_Assessments_BcmBiaAssessmentId",
                        column: x => x.BcmBiaAssessmentId,
                        principalTable: "BCM_BIA_Assessments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Impacts_BCM_BIA_ImpactCriterias_BcmBiaImpactCriteriaId",
                        column: x => x.BcmBiaImpactCriteriaId,
                        principalTable: "BCM_BIA_ImpactCriterias",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Impacts_BCM_BIA_ImpactPeriods_BcmBiaImpactPeriodId",
                        column: x => x.BcmBiaImpactPeriodId,
                        principalTable: "BCM_BIA_ImpactPeriods",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BIA_Impacts_BCM_BIA_PeriodImpacts_BcmBiaPeriodImpactId",
                        column: x => x.BcmBiaPeriodImpactId,
                        principalTable: "BCM_BIA_PeriodImpacts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Impacts_BcmBiaAssessmentId",
                table: "BCM_BIA_Impacts",
                column: "BcmBiaAssessmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Impacts_BcmBiaImpactCriteriaId",
                table: "BCM_BIA_Impacts",
                column: "BcmBiaImpactCriteriaId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Impacts_BcmBiaImpactPeriodId",
                table: "BCM_BIA_Impacts",
                column: "BcmBiaImpactPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BIA_Impacts_BcmBiaPeriodImpactId",
                table: "BCM_BIA_Impacts",
                column: "BcmBiaPeriodImpactId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BIA_Impacts");
        }
    }
}
