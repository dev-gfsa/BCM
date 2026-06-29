using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_BCP_AddBcmBcpPlanCommunicationChannel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_BCP_PlanCommunicationChannels",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BcmBcpPlanId = table.Column<long>(type: "bigint", nullable: true),
                    BcmBcpCommunicationChannelTypeId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_BCP_PlanCommunicationChannels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanCommunicationChannels_BCM_BCP_CommunicationChannelTypes_BcmBcpCommunicationChannelTypeId",
                        column: x => x.BcmBcpCommunicationChannelTypeId,
                        principalTable: "BCM_BCP_CommunicationChannelTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BCM_BCP_PlanCommunicationChannels_BCM_BCP_Plans_BcmBcpPlanId",
                        column: x => x.BcmBcpPlanId,
                        principalTable: "BCM_BCP_Plans",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanCommunicationChannels_BcmBcpCommunicationChannelTypeId",
                table: "BCM_BCP_PlanCommunicationChannels",
                column: "BcmBcpCommunicationChannelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BCM_BCP_PlanCommunicationChannels_BcmBcpPlanId",
                table: "BCM_BCP_PlanCommunicationChannels",
                column: "BcmBcpPlanId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_BCP_PlanCommunicationChannels");
        }
    }
}
