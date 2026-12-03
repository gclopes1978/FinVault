using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.Investments.Migrations
{
    /// <inheritdoc />
    public partial class AddUserScopedInvestmentEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbTransactions",
                table: "XtbTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbOpenPositions",
                table: "XtbOpenPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbOpenPositions_OpenTimeUtc",
                table: "XtbOpenPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbOpenPositions_Ticker",
                table: "XtbOpenPositions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbClosedPositions",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_CloseTimeUtc",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_PositionId",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_Ticker",
                table: "XtbClosedPositions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbCashOperations",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_OperationId",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_Ticker",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_Time",
                table: "XtbCashOperations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trading212Transactions",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_T212Id",
                table: "Trading212Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trading212PdfStatements",
                table: "Trading212PdfStatements");

            migrationBuilder.DropIndex(
                name: "IX_Trading212PdfStatements_SourceDocumentId",
                table: "Trading212PdfStatements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Positions",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Positions_Symbol_Source",
                table: "Positions");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "XtbTransactions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "XtbOpenPositions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "XtbClosedPositions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "XtbCashOperations",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "CurrencyStampDutyReserveTax",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "CurrencyCurrencyConversionFee",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Trading212Transactions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Trading212PdfStatements",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Positions",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "AssetClass",
                table: "Positions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Isin",
                table: "Positions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbTransactions",
                table: "XtbTransactions",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbOpenPositions",
                table: "XtbOpenPositions",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbClosedPositions",
                table: "XtbClosedPositions",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbCashOperations",
                table: "XtbCashOperations",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trading212Transactions",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "Id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trading212PdfStatements",
                table: "Trading212PdfStatements",
                columns: new[] { "Id", "UserId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Positions",
                table: "Positions",
                columns: new[] { "Id", "UserId" });

            migrationBuilder.CreateTable(
                name: "Trading212CryptoTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ExecutionId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    OrderId = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    AssetSymbol = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Direction = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Time = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    ExecutionPrice = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    RealizedProfitLoss = table.Column<decimal>(type: "decimal(18,8)", precision: 18, scale: 8, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212CryptoTransactions", x => new { x.Id, x.UserId });
                });

            migrationBuilder.CreateIndex(
                name: "IX_XtbTransactions_UserId_TransactionDate",
                table: "XtbTransactions",
                columns: new[] { "UserId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbOpenPositions_UserId_InstrumentPosition",
                table: "XtbOpenPositions",
                columns: new[] { "UserId", "InstrumentPosition" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XtbOpenPositions_UserId_OpenTimeUtc",
                table: "XtbOpenPositions",
                columns: new[] { "UserId", "OpenTimeUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbOpenPositions_UserId_Ticker",
                table: "XtbOpenPositions",
                columns: new[] { "UserId", "Ticker" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_UserId_CloseTimeUtc",
                table: "XtbClosedPositions",
                columns: new[] { "UserId", "CloseTimeUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_UserId_PositionId",
                table: "XtbClosedPositions",
                columns: new[] { "UserId", "PositionId" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_UserId_Ticker",
                table: "XtbClosedPositions",
                columns: new[] { "UserId", "Ticker" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_UserId_OperationId",
                table: "XtbCashOperations",
                columns: new[] { "UserId", "OperationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_UserId_Ticker",
                table: "XtbCashOperations",
                columns: new[] { "UserId", "Ticker" });

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_UserId_Time",
                table: "XtbCashOperations",
                columns: new[] { "UserId", "Time" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_UserId_T212Id",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "T212Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_UserId_Time",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "Time" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212PdfStatements_UserId_SourceDocumentId",
                table: "Trading212PdfStatements",
                columns: new[] { "UserId", "SourceDocumentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Positions_UserId_Symbol_Source_AssetClass",
                table: "Positions",
                columns: new[] { "UserId", "Symbol", "Source", "AssetClass" },
                unique: true,
                filter: "[AssetClass] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "ExecutionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_Time",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "Time" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Trading212CryptoTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbTransactions",
                table: "XtbTransactions");

            migrationBuilder.DropIndex(
                name: "IX_XtbTransactions_UserId_TransactionDate",
                table: "XtbTransactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbOpenPositions",
                table: "XtbOpenPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbOpenPositions_UserId_InstrumentPosition",
                table: "XtbOpenPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbOpenPositions_UserId_OpenTimeUtc",
                table: "XtbOpenPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbOpenPositions_UserId_Ticker",
                table: "XtbOpenPositions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbClosedPositions",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_UserId_CloseTimeUtc",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_UserId_PositionId",
                table: "XtbClosedPositions");

            migrationBuilder.DropIndex(
                name: "IX_XtbClosedPositions_UserId_Ticker",
                table: "XtbClosedPositions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_XtbCashOperations",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_UserId_OperationId",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_UserId_Ticker",
                table: "XtbCashOperations");

            migrationBuilder.DropIndex(
                name: "IX_XtbCashOperations_UserId_Time",
                table: "XtbCashOperations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trading212Transactions",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_T212Id",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_Time",
                table: "Trading212Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trading212PdfStatements",
                table: "Trading212PdfStatements");

            migrationBuilder.DropIndex(
                name: "IX_Trading212PdfStatements_UserId_SourceDocumentId",
                table: "Trading212PdfStatements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Positions",
                table: "Positions");

            migrationBuilder.DropIndex(
                name: "IX_Positions_UserId_Symbol_Source_AssetClass",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "XtbTransactions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "XtbOpenPositions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "XtbClosedPositions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "XtbCashOperations");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Trading212PdfStatements");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "AssetClass",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "Isin",
                table: "Positions");

            migrationBuilder.AlterColumn<string>(
                name: "CurrencyStampDutyReserveTax",
                table: "Trading212Transactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AlterColumn<string>(
                name: "CurrencyCurrencyConversionFee",
                table: "Trading212Transactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbTransactions",
                table: "XtbTransactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbOpenPositions",
                table: "XtbOpenPositions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbClosedPositions",
                table: "XtbClosedPositions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_XtbCashOperations",
                table: "XtbCashOperations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trading212Transactions",
                table: "Trading212Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trading212PdfStatements",
                table: "Trading212PdfStatements",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Positions",
                table: "Positions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_XtbOpenPositions_OpenTimeUtc",
                table: "XtbOpenPositions",
                column: "OpenTimeUtc");

            migrationBuilder.CreateIndex(
                name: "IX_XtbOpenPositions_Ticker",
                table: "XtbOpenPositions",
                column: "Ticker");

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_CloseTimeUtc",
                table: "XtbClosedPositions",
                column: "CloseTimeUtc");

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_PositionId",
                table: "XtbClosedPositions",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_XtbClosedPositions_Ticker",
                table: "XtbClosedPositions",
                column: "Ticker");

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_OperationId",
                table: "XtbCashOperations",
                column: "OperationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_Ticker",
                table: "XtbCashOperations",
                column: "Ticker");

            migrationBuilder.CreateIndex(
                name: "IX_XtbCashOperations_Time",
                table: "XtbCashOperations",
                column: "Time");

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_T212Id",
                table: "Trading212Transactions",
                column: "T212Id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trading212PdfStatements_SourceDocumentId",
                table: "Trading212PdfStatements",
                column: "SourceDocumentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Positions_Symbol_Source",
                table: "Positions",
                columns: new[] { "Symbol", "Source" },
                unique: true);
        }
    }
}
