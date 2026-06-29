using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddObjectiveMeasure : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ObjectiveMeasures",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MetricOfObjective = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetScore = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualScore = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PlannedInitiatives = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewPlannedDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TargetCompletionDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActualCompletionDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmPolicyObjectiveId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ObjectiveMeasures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ObjectiveMeasures_BCM_PolicyObjectives_BcmPolicyObjectiveId",
                        column: x => x.BcmPolicyObjectiveId,
                        principalTable: "BCM_PolicyObjectives",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ObjectiveMeasures_BcmPolicyObjectiveId",
                table: "BCM_ObjectiveMeasures",
                column: "BcmPolicyObjectiveId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ObjectiveMeasures");

        }
    }
}
