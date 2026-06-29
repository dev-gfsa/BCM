using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmITServiceAppDepartment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ITServiceAppDepartments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmITServiceAppId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ITServiceAppDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ITServiceAppDepartments_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ITServiceAppDepartments_BCM_ITServiceApps_BcmITServiceAppId",
                        column: x => x.BcmITServiceAppId,
                        principalTable: "BCM_ITServiceApps",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ITServiceAppDepartments_BcmDepartmentId",
                table: "BCM_ITServiceAppDepartments",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ITServiceAppDepartments_BcmITServiceAppId",
                table: "BCM_ITServiceAppDepartments",
                column: "BcmITServiceAppId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ITServiceAppDepartments");
        }
    }
}
