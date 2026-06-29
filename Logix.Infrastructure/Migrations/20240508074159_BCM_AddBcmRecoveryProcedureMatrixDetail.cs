using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmRecoveryProcedureMatrixDetail : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_RecoveryProcedureMatrixDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Responsibility = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmRecoveryProcedureMatrixId = table.Column<long>(type: "bigint", nullable: true),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmTeamId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_RecoveryProcedureMatrixDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_RecoveryProcedureMatrixDetails_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_RecoveryProcedureMatrixDetails_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_RecoveryProcedureMatrixDetails_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_RecoveryProcedureMatrixDetails_BCM_RecoveryProcedureMatrixs_BcmRecoveryProcedureMatrixId",
                        column: x => x.BcmRecoveryProcedureMatrixId,
                        principalTable: "BCM_RecoveryProcedureMatrixs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_RecoveryProcedureMatrixDetails_BCM_Teams_BcmTeamId",
                        column: x => x.BcmTeamId,
                        principalTable: "BCM_Teams",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_RecoveryProcedureMatrixDetails_BcmDepartmentId",
                table: "BCM_RecoveryProcedureMatrixDetails",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_RecoveryProcedureMatrixDetails_BcmDocumentId",
                table: "BCM_RecoveryProcedureMatrixDetails",
                column: "BcmDocumentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_RecoveryProcedureMatrixDetails_BcmEmployeeId",
                table: "BCM_RecoveryProcedureMatrixDetails",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_RecoveryProcedureMatrixDetails_BcmRecoveryProcedureMatrixId",
                table: "BCM_RecoveryProcedureMatrixDetails",
                column: "BcmRecoveryProcedureMatrixId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_RecoveryProcedureMatrixDetails_BcmTeamId",
                table: "BCM_RecoveryProcedureMatrixDetails",
                column: "BcmTeamId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_RecoveryProcedureMatrixDetails");
        }
    }
}
