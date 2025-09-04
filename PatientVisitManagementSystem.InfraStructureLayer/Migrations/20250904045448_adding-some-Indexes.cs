using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientVisitManagementSystem.InfraStructureLayer.Migrations
{
    /// <inheritdoc />
    public partial class addingsomeIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "TestName",
                table: "LabResults",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Visits_Date",
                table: "Visits",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_LabResults_TestName",
                table: "LabResults",
                column: "TestName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Visits_Date",
                table: "Visits");

            migrationBuilder.DropIndex(
                name: "IX_LabResults_TestName",
                table: "LabResults");

            migrationBuilder.AlterColumn<string>(
                name: "TestName",
                table: "LabResults",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
