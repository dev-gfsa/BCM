using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmEmployeePrevious : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_EmployeePositions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmPositionId = table.Column<long>(type: "bigint", nullable: true),
                    BcmPreviousPositionId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_EmployeePositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_EmployeePositions_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_EmployeePositions_BCM_Positions_BcmPositionId",
                        column: x => x.BcmPositionId,
                        principalTable: "BCM_Positions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_EmployeePositions_BCM_Positions_BcmPreviousPositionId",
                        column: x => x.BcmPreviousPositionId,
                        principalTable: "BCM_Positions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_EmployeePositions_BcmEmployeeId",
                table: "BCM_EmployeePositions",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_EmployeePositions_BcmPositionId",
                table: "BCM_EmployeePositions",
                column: "BcmPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_EmployeePositions_BcmPreviousPositionId",
                table: "BCM_EmployeePositions",
                column: "BcmPreviousPositionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_EmployeePositions");
        }
    }
}
