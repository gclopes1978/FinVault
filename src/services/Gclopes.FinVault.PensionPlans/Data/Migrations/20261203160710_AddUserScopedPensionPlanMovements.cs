using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.PensionPlans.data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserScopedPensionPlanMovements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "PensionInsuranceMovements",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "PensionFundMovements",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_PensionInsuranceMovements_UserId_Date",
                table: "PensionInsuranceMovements",
                columns: new[] { "UserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_PensionFundMovements_UserId_Date",
                table: "PensionFundMovements",
                columns: new[] { "UserId", "Date" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PensionInsuranceMovements_UserId_Date",
                table: "PensionInsuranceMovements");

            migrationBuilder.DropIndex(
                name: "IX_PensionFundMovements_UserId_Date",
                table: "PensionFundMovements");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PensionInsuranceMovements");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "PensionFundMovements");
        }
    }
}
