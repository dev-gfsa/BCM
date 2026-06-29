using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Pro_AddBcmApplicationProActivity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ApplicationProActivities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmApplicationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmProActivityId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ApplicationProActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationProActivities_BCM_Applications_BcmApplicationId",
                        column: x => x.BcmApplicationId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationProActivities_BCM_Pro_Activities_BcmProActivityId",
                        column: x => x.BcmProActivityId,
                        principalTable: "BCM_Pro_Activities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationProActivities_BcmApplicationId",
                table: "BCM_ApplicationProActivities",
                column: "BcmApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationProActivities_BcmProActivityId",
                table: "BCM_ApplicationProActivities",
                column: "BcmProActivityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ApplicationProActivities");
        }
    }
}
