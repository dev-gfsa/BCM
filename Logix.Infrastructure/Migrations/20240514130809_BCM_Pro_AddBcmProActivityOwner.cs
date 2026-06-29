using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Pro_AddBcmProActivityOwner : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_Pro_ActivityOwners",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmProActivityId = table.Column<long>(type: "bigint", nullable: true),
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
                    table.PrimaryKey("PK_BCM_Pro_ActivityOwners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_Pro_ActivityOwners_BCM_Departments_BcmDepartmentId",
                        column: x => x.BcmDepartmentId,
                        principalTable: "BCM_Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Pro_ActivityOwners_BCM_Functions_BcmFunctionId",
                        column: x => x.BcmFunctionId,
                        principalTable: "BCM_Functions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Pro_ActivityOwners_BCM_Pro_Activities_BcmProActivityId",
                        column: x => x.BcmProActivityId,
                        principalTable: "BCM_Pro_Activities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_ActivityOwners_BcmDepartmentId",
                table: "BCM_Pro_ActivityOwners",
                column: "BcmDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_ActivityOwners_BcmFunctionId",
                table: "BCM_Pro_ActivityOwners",
                column: "BcmFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_ActivityOwners_BcmProActivityId",
                table: "BCM_Pro_ActivityOwners",
                column: "BcmProActivityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_Pro_ActivityOwners");
        }
    }
}
