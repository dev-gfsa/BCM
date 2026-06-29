using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Pro_AddBcmProActivityPersonsInvolve : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_Pro_ActivityPersonsInvolves",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmProActivityId = table.Column<long>(type: "bigint", nullable: true),
                    BcmEmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_Pro_ActivityPersonsInvolves", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_Pro_ActivityPersonsInvolves_BCM_Employees_BcmEmployeeId",
                        column: x => x.BcmEmployeeId,
                        principalTable: "BCM_Employees",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_Pro_ActivityPersonsInvolves_BCM_Pro_Activities_BcmProActivityId",
                        column: x => x.BcmProActivityId,
                        principalTable: "BCM_Pro_Activities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_ActivityPersonsInvolves_BcmEmployeeId",
                table: "BCM_Pro_ActivityPersonsInvolves",
                column: "BcmEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_ActivityPersonsInvolves_BcmProActivityId",
                table: "BCM_Pro_ActivityPersonsInvolves",
                column: "BcmProActivityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_Pro_ActivityPersonsInvolves");
        }
    }
}
