using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmApplicationDependency : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ApplicationDependencies",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DependencyId = table.Column<long>(type: "bigint", nullable: true),
                    BcmApplicationId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ApplicationDependencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationDependencies_BCM_Applications_BcmApplicationId",
                        column: x => x.BcmApplicationId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationDependencies_BCM_Applications_DependencyId",
                        column: x => x.DependencyId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationDependencies_BcmApplicationId",
                table: "BCM_ApplicationDependencies",
                column: "BcmApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationDependencies_DependencyId",
                table: "BCM_ApplicationDependencies",
                column: "DependencyId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ApplicationDependencies");
        }
    }
}
