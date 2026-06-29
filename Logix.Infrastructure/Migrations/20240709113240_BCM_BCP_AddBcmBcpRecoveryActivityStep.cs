using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpRecoveryActivityStep : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_RecoveryActivitySteps",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeFrame = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    MetricForSuccess = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResourceRequired = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmVendorId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBcpRecoveryActivityId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_RecoveryActivitySteps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_RecoveryActivitySteps_BCM_BCP_RecoveryActivities_BcmBcpRecoveryActivityId",
                        column: x => x.BcmBcpRecoveryActivityId,
                        principalTable: "BCM_BCP_RecoveryActivities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_RecoveryActivitySteps_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_RecoveryActivitySteps_BCM_Vendors_BcmVendorId",
                        column: x => x.BcmVendorId,
                        principalTable: "BCM_Vendors",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_RecoveryActivitySteps_BcmBcpRecoveryActivityId",
                table: "BCM_BCP_RecoveryActivitySteps",
                column: "BcmBcpRecoveryActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_RecoveryActivitySteps_BcmEmployeeId",
                table: "BCM_BCP_RecoveryActivitySteps",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_RecoveryActivitySteps_BcmVendorId",
                table: "BCM_BCP_RecoveryActivitySteps",
                column: "BcmVendorId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_RecoveryActivitySteps");
        }
    }
}
