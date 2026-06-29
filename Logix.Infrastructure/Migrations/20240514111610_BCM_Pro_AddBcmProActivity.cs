using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Logix.Infrastructure.Migrations
{
    public partial class BCM_Pro_AddBcmProActivity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BCM_Pro_Activities",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftOfOperation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DaysOfOperation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DailyPeakDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeeklyPeakDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MonthlyPeakDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnnualPeakDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActivityClassificationId = table.Column<long>(type: "bigint", nullable: true),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                    ModifiedBy = table.Column<long>(type: "bigint", nullable: true),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: true, defaultValueSql: "((0))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BCM_Pro_Activities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BCM_Pro_Activities_BCM_LookupData_ActivityClassificationId",
                        column: x => x.ActivityClassificationId,
                        principalTable: "BCM_LookupData",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BCM_Pro_Activities_ActivityClassificationId",
                table: "BCM_Pro_Activities",
                column: "ActivityClassificationId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BCM_Pro_Activities");
        }
    }
}
