using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Gclopes.FinVault.Investments.Migrations
{
    /// <inheritdoc />
    public partial class SyncInvestmentsModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_T212Id",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_Time",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_Time",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropColumn(
                name: "Action",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyConversionFee",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyCurrencyConversionFee",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyPricePerShare",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyStampDutyReserveTax",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyTotal",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CurrencyWithholdingTax",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "NumberOfShares",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "PricePerShare",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "StampDutyReserveTax",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "T212Id",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Ticker",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "WithholdingTax",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Trading212CryptoTransactions");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "Trading212Transactions",
                newName: "CreatedAtUtc");

            migrationBuilder.RenameColumn(
                name: "Time",
                table: "Trading212CryptoTransactions",
                newName: "CreatedAtUtc");

            migrationBuilder.AlterColumn<string>(
                name: "Isin",
                table: "Trading212Transactions",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12);

            migrationBuilder.AlterColumn<string>(
                name: "ExchangeRate",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AddColumn<string>(
                name: "Direction",
                table: "Trading212Transactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExchangeAndGovernmentTaxes",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExchangeFee",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutionDate",
                table: "Trading212Transactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutionPrice",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutionValue",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutionVenue",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FinalValue",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Instrument",
                table: "Trading212Transactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderId",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OrderType",
                table: "Trading212Transactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Quantity",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnValue",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Session",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Trading212PdfStatementId",
                table: "Trading212Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Value",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<string>(
                name: "RealizedProfitLoss",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<string>(
                name: "Quantity",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ExecutionPrice",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,8)",
                oldPrecision: 18,
                oldScale: 8);

            migrationBuilder.AlterColumn<string>(
                name: "ExecutionId",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "Direction",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "AssetSymbol",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32);

            migrationBuilder.AddColumn<string>(
                name: "AssetName",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExecutionDate",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Trading212PdfStatementId",
                table: "Trading212CryptoTransactions",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Trading212CashTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Time = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Trading212PdfStatementId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212CashTransactions", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_Trading212CashTransactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                        columns: x => new { x.Trading212PdfStatementId, x.UserId },
                        principalTable: "Trading212PdfStatements",
                        principalColumns: new[] { "Id", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trading212CryptoCashTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Time = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    Type = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Amount = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Trading212PdfStatementId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212CryptoCashTransactions", x => new { x.Id, x.UserId });
                    table.ForeignKey(
                        name: "FK_Trading212CryptoCashTransactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                        columns: x => new { x.Trading212PdfStatementId, x.UserId },
                        principalTable: "Trading212PdfStatements",
                        principalColumns: new[] { "Id", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trading212CryptoPositions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    AssetSymbol = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    AssetName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Quantity = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    OpenPrice = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CurrentPrice = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    UnrealizedProfitLoss = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Value = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Trading212PdfStatementId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212CryptoPositions", x => new { x.Id, x.UserId });
                    table.ForeignKey(
                        name: "FK_Trading212CryptoPositions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                        columns: x => new { x.Trading212PdfStatementId, x.UserId },
                        principalTable: "Trading212PdfStatements",
                        principalColumns: new[] { "Id", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Trading212Dividends",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Isin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IssuerCountry = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EligibleAssets = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AmountPerShare = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalInstrumentCurrency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WithholdingTaxRate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WithholdingTax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExchangeRate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAccountCurrency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Trading212PdfStatementId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212Dividends", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trading212Positions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    Isin = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: true),
                    Quantity = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    AveragePrice = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    CurrentPrice = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    InstrumentCurrencyReturn = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    InstrumentCurrencyValue = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    ExchangeRate = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    AccountCurrencyReturn = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    AccountCurrencyValue = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Trading212PdfStatementId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trading212Positions", x => new { x.UserId, x.Id });
                    table.ForeignKey(
                        name: "FK_Trading212Positions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                        columns: x => new { x.Trading212PdfStatementId, x.UserId },
                        principalTable: "Trading212PdfStatements",
                        principalColumns: new[] { "Id", "UserId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_Trading212PdfStatementId_UserId",
                table: "Trading212Transactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_UserId_ExecutionDate",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "ExecutionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_UserId_OrderId",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "OrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Transactions_UserId_Trading212PdfStatementId",
                table: "Trading212Transactions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionDate",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "ExecutionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "ExecutionId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_OrderId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "OrderId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_Trading212PdfStatementId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CashTransactions_Trading212PdfStatementId_UserId",
                table: "Trading212CashTransactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CashTransactions_UserId_Time",
                table: "Trading212CashTransactions",
                columns: new[] { "UserId", "Time" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CashTransactions_UserId_Trading212PdfStatementId",
                table: "Trading212CashTransactions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoCashTransactions_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoCashTransactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoCashTransactions_UserId_Time",
                table: "Trading212CryptoCashTransactions",
                columns: new[] { "UserId", "Time" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoCashTransactions_UserId_Trading212PdfStatementId",
                table: "Trading212CryptoCashTransactions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoPositions_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoPositions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoPositions_UserId_AssetSymbol",
                table: "Trading212CryptoPositions",
                columns: new[] { "UserId", "AssetSymbol" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoPositions_UserId_Trading212PdfStatementId",
                table: "Trading212CryptoPositions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Positions_Trading212PdfStatementId_UserId",
                table: "Trading212Positions",
                columns: new[] { "Trading212PdfStatementId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Positions_UserId_Isin",
                table: "Trading212Positions",
                columns: new[] { "UserId", "Isin" });

            migrationBuilder.CreateIndex(
                name: "IX_Trading212Positions_UserId_Trading212PdfStatementId",
                table: "Trading212Positions",
                columns: new[] { "UserId", "Trading212PdfStatementId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Trading212CryptoTransactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" },
                principalTable: "Trading212PdfStatements",
                principalColumns: new[] { "Id", "UserId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trading212Transactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                table: "Trading212Transactions",
                columns: new[] { "Trading212PdfStatementId", "UserId" },
                principalTable: "Trading212PdfStatements",
                principalColumns: new[] { "Id", "UserId" },
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trading212CryptoTransactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Trading212Transactions_Trading212PdfStatements_Trading212PdfStatementId_UserId",
                table: "Trading212Transactions");

            migrationBuilder.DropTable(
                name: "Trading212CashTransactions");

            migrationBuilder.DropTable(
                name: "Trading212CryptoCashTransactions");

            migrationBuilder.DropTable(
                name: "Trading212CryptoPositions");

            migrationBuilder.DropTable(
                name: "Trading212Dividends");

            migrationBuilder.DropTable(
                name: "Trading212Positions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_Trading212PdfStatementId_UserId",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_ExecutionDate",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_OrderId",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212Transactions_UserId_Trading212PdfStatementId",
                table: "Trading212Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_Trading212PdfStatementId_UserId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionDate",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_OrderId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropIndex(
                name: "IX_Trading212CryptoTransactions_UserId_Trading212PdfStatementId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropColumn(
                name: "Direction",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExchangeAndGovernmentTaxes",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExchangeFee",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExecutionDate",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExecutionPrice",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExecutionValue",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ExecutionVenue",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "FinalValue",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Instrument",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "OrderType",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "ReturnValue",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Session",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "Trading212PdfStatementId",
                table: "Trading212Transactions");

            migrationBuilder.DropColumn(
                name: "AssetName",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropColumn(
                name: "ExecutionDate",
                table: "Trading212CryptoTransactions");

            migrationBuilder.DropColumn(
                name: "Trading212PdfStatementId",
                table: "Trading212CryptoTransactions");

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                table: "Trading212Transactions",
                newName: "Time");

            migrationBuilder.RenameColumn(
                name: "CreatedAtUtc",
                table: "Trading212CryptoTransactions",
                newName: "Time");

            migrationBuilder.AlterColumn<string>(
                name: "Isin",
                table: "Trading212Transactions",
                type: "nvarchar(12)",
                maxLength: 12,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(12)",
                oldMaxLength: 12,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExchangeRate",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Action",
                table: "Trading212Transactions",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Trading212Transactions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "CurrencyConversionFee",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CurrencyCurrencyConversionFee",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyPricePerShare",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyStampDutyReserveTax",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyTotal",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CurrencyWithholdingTax",
                table: "Trading212Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "Trading212Transactions",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Trading212Transactions",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NumberOfShares",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerShare",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "StampDutyReserveTax",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "T212Id",
                table: "Trading212Transactions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Ticker",
                table: "Trading212Transactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WithholdingTax",
                table: "Trading212Transactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "Value",
                table: "Trading212CryptoTransactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "RealizedProfitLoss",
                table: "Trading212CryptoTransactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "Trading212CryptoTransactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExecutionPrice",
                table: "Trading212CryptoTransactions",
                type: "decimal(18,8)",
                precision: 18,
                scale: 8,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "nvarchar(64)",
                oldMaxLength: 64,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ExecutionId",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Direction",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AssetSymbol",
                table: "Trading212CryptoTransactions",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(32)",
                oldMaxLength: 32,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Trading212CryptoTransactions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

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
                name: "IX_Trading212CryptoTransactions_UserId_ExecutionId",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "ExecutionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trading212CryptoTransactions_UserId_Time",
                table: "Trading212CryptoTransactions",
                columns: new[] { "UserId", "Time" });
        }
    }
}
