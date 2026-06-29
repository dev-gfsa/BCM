using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmObjectiveMeasureDepartment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ObjectiveMeasureDepartments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmObjectiveMeasureId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ObjectiveMeasureDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ObjectiveMeasureDepartments_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ObjectiveMeasureDepartments_BCM_ObjectiveMeasures_BcmObjectiveMeasureId",
                        column: x => x.BcmObjectiveMeasureId,
                        principalTable: "BCM_ObjectiveMeasures",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ObjectiveMeasureDepartments_BcmDepartmentId",
                table: "BCM_ObjectiveMeasureDepartments",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ObjectiveMeasureDepartments_BcmObjectiveMeasureId",
                table: "BCM_ObjectiveMeasureDepartments",
                column: "BcmObjectiveMeasureId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ObjectiveMeasureDepartments");
        }
    }
}
