using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.CurrentAccount.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Movements_TransactionDate_ValueDate",
                table: "Movements");

            migrationBuilder.DropIndex(
                name: "IX_Movements_Type",
                table: "Movements");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Movements",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "BankStatements",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_UserId_TransactionDate_ValueDate",
                table: "Movements",
                columns: new[] { "UserId", "TransactionDate", "ValueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Movements_UserId_Type",
                table: "Movements",
                columns: new[] { "UserId", "Type" });

            migrationBuilder.CreateIndex(
                name: "IX_BankStatements_UserId_ProcessedAt",
                table: "BankStatements",
                columns: new[] { "UserId", "ProcessedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId_Timestamp",
                table: "AuditLogs",
                columns: new[] { "UserId", "Timestamp" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Movements_UserId_TransactionDate_ValueDate",
                table: "Movements");

            migrationBuilder.DropIndex(
                name: "IX_Movements_UserId_Type",
                table: "Movements");

            migrationBuilder.DropIndex(
                name: "IX_BankStatements_UserId_ProcessedAt",
                table: "BankStatements");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId_Timestamp",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Movements");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "BankStatements");

            migrationBuilder.CreateIndex(
                name: "IX_Movements_TransactionDate_ValueDate",
                table: "Movements",
                columns: new[] { "TransactionDate", "ValueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Movements_Type",
                table: "Movements",
                column: "Type");
        }
    }
}
