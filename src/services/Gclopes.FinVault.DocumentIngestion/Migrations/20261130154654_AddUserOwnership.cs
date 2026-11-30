using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.DocumentIngestion.Migrations
{
    /// <inheritdoc />
    public partial class AddUserOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UploadedDocuments_UploadedAt",
                table: "UploadedDocuments");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UploadedDocuments",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_UploadedDocuments_UserId_UploadedAt",
                table: "UploadedDocuments",
                columns: new[] { "UserId", "UploadedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UploadedDocuments_UserId_UploadedAt",
                table: "UploadedDocuments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UploadedDocuments");

            migrationBuilder.CreateIndex(
                name: "IX_UploadedDocuments_UploadedAt",
                table: "UploadedDocuments",
                column: "UploadedAt");
        }
    }
}
