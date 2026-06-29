using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmTeamPosition : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_TeamPositions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmPositionId = table.Column<long>(type: "bigint", nullable: true),
                    BcmTeamId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_TeamPositions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_TeamPositions_BCM_Positions_BcmPositionId",
                        column: x => x.BcmPositionId,
                        principalTable: "BCM_Positions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_TeamPositions_BCM_Teams_BcmTeamId",
                        column: x => x.BcmTeamId,
                        principalTable: "BCM_Teams",
                        principalColumn: "Id");
                });


            migrationBuilder.CreateIndex(
                name: "IX_BCM_TeamPositions_BcmPositionId",
                table: "BCM_TeamPositions",
                column: "BcmPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_TeamPositions_BcmTeamId",
                table: "BCM_TeamPositions",
                column: "BcmTeamId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_TeamPositions");
        }
    }
}
