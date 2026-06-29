using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmFunctionDepartment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_FunctionDepartments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmDepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    BcmFunctionId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_FunctionDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_FunctionDepartments_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_FunctionDepartments_BCM_Functions_BcmFunctionId",
                        column: x => x.BcmFunctionId,
                        principalTable: "BCM_Functions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_FunctionDepartments_BcmDepartmentId",
                table: "BCM_FunctionDepartments",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_FunctionDepartments_BcmFunctionId",
                table: "BCM_FunctionDepartments",
                column: "BcmFunctionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_FunctionDepartments");
        }
    }
}
