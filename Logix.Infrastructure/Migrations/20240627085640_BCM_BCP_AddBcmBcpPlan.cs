using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpPlan : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_Plans",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Overview = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Policy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Objective = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NextReviewDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Template = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    ApprovalStateId = table.Column<long>(type: "bigint", nullable: true),
                    BCPLeadId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_Plans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Plans_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Plans_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Plans_BCM_Employees_BCPLeadId",
                        column: x => x.BCPLeadId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Plans_BCM_LookupData_ApprovalStateId",
                        column: x => x.ApprovalStateId,
                        principalTable: "BCM_LookupData",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Plans_ApprovalStateId",
                table: "BCM_BCP_Plans",
                column: "ApprovalStateId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Plans_BcmDepartmentId",
                table: "BCM_BCP_Plans",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Plans_BcmEmployeeId",
                table: "BCM_BCP_Plans",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Plans_BCPLeadId",
                table: "BCM_BCP_Plans",
                column: "BCPLeadId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_Plans");
        }
    }
}
