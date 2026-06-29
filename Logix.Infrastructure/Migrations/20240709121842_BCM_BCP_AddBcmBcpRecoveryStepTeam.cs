using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpRecoveryStepTeam : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_RecoveryStepTeams",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmTeamId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBcpRecoveryActivityStepId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_RecoveryStepTeams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_RecoveryStepTeams_BCM_BCP_RecoveryActivitySteps_BcmBcpRecoveryActivityStepId",
                        column: x => x.BcmBcpRecoveryActivityStepId,
                        principalTable: "BCM_BCP_RecoveryActivitySteps",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_RecoveryStepTeams_BCM_Teams_BcmTeamId",
                        column: x => x.BcmTeamId,
                        principalTable: "BCM_Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_RecoveryStepTeams_BcmBcpRecoveryActivityStepId",
                table: "BCM_BCP_RecoveryStepTeams",
                column: "BcmBcpRecoveryActivityStepId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_RecoveryStepTeams_BcmTeamId",
                table: "BCM_BCP_RecoveryStepTeams",
                column: "BcmTeamId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_RecoveryStepTeams");
        }
    }
}
