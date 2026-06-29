using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_AddBcmApplicationContact : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_ApplicationContacts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmApplicationId = table.Column<long>(type: "bigint", nullable: true),
                    BcmContactId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_ApplicationContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationContacts_BCM_Applications_BcmApplicationId",
                        column: x => x.BcmApplicationId,
                        principalTable: "BCM_Applications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_ApplicationContacts_BCM_Contacts_BcmContactId",
                        column: x => x.BcmContactId,
                        principalTable: "BCM_Contacts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationContacts_BcmApplicationId",
                table: "BCM_ApplicationContacts",
                column: "BcmApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_ApplicationContacts_BcmContactId",
                table: "BCM_ApplicationContacts",
                column: "BcmContactId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_ApplicationContacts");
        }
    }
}
