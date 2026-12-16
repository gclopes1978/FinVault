using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.SavingsCertificates.Migrations
{
    /// <inheritdoc />
    public partial class SyncSavingsCertificatesModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "SavingsBonds",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_SavingsBonds_UserId_SubscriptionDate",
                table: "SavingsBonds",
                columns: new[] { "UserId", "SubscriptionDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SavingsBonds_UserId_SubscriptionDate",
                table: "SavingsBonds");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SavingsBonds");
        }
    }
}
