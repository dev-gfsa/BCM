using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpRole : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_Roles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Responsibilities = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BcmBcpPlanId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    AlternativeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_Roles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Roles_BCM_BCP_Plans_BcmBcpPlanId",
                        column: x => x.BcmBcpPlanId,
                        principalTable: "BCM_BCP_Plans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Roles_BCM_Employees_AlternativeId",
                        column: x => x.AlternativeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_Roles_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Roles_AlternativeId",
                table: "BCM_BCP_Roles",
                column: "AlternativeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Roles_BcmBcpPlanId",
                table: "BCM_BCP_Roles",
                column: "BcmBcpPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_Roles_BcmEmployeeId",
                table: "BCM_BCP_Roles",
                column: "BcmEmployeeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_Roles");
        }
    }
}
