using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmApplicationDocument : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ApplicationDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmApplicationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmDocumentId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ApplicationDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationDocuments_BCM_Applications_BcmApplicationId",
                        column: x => x.BcmApplicationId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationDocuments_BCM_Documents_BcmDocumentId",
                        column: x => x.BcmDocumentId,
                        principalTable: "BCM_Documents",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationDocuments_BcmApplicationId",
                table: "BCM_ApplicationDocuments",
                column: "BcmApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationDocuments_BcmDocumentId",
                table: "BCM_ApplicationDocuments",
                column: "BcmDocumentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ApplicationDocuments");
        }
    }
}
