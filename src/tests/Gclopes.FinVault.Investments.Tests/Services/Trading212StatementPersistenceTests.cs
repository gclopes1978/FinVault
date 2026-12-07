using FluentAssertions;
using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Services.Implementations.Trading212;
using Gclopes.FinVault.Investments.Tests.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Text.Json;

namespace Gclopes.FinVault.Investments.Tests.Services;

public class Trading212StatementPersistenceTests
{
    private const string UserId = "user-001";
    private const string SourceDocumentId = "document-001";

    private static async Task<FinVaultInvestmentsDb> CreateDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<FinVaultInvestmentsDb>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        var dbContext = new SqliteFinVaultInvestmentsDb(options);

        await dbContext.Database.OpenConnectionAsync(
            TestContext.Current.CancellationToken);

        await dbContext.Database.EnsureCreatedAsync(
            TestContext.Current.CancellationToken);

        return dbContext;
    }

    private static Trading212ImportService CreateService(
        FinVaultInvestmentsDb dbContext)
    {
        var persistence = new Trading212StatementPersistence(dbContext);
        var logger = Mock.Of<ILogger<Trading212ImportService>>();

        return new Trading212ImportService(
            persistence,
            logger);
    }

    [Fact]
    public async Task ImportAsync_ShouldPersistFullPayloadAndUpsertBySourceDocumentId()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        var service = CreateService(dbContext);

        using var firstPayload = JsonDocument.Parse(CreatePayload("AAPL"));

        var firstCount = await service.ImportAsync(
            UserId,
            new Trading212StatementImportRequest(
                SourceDocumentId,
                firstPayload.RootElement.Clone()),
            cancellationToken);

        using var updatedPayload = JsonDocument.Parse(CreatePayload("MSFT"));

        var updatedCount = await service.ImportAsync(
            UserId,
            new Trading212StatementImportRequest(
                SourceDocumentId,
                updatedPayload.RootElement.Clone()),
            cancellationToken);

        using var otherUserPayload = JsonDocument.Parse(CreatePayload("GOOG"));

        await service.ImportAsync(
            "user-002",
            new Trading212StatementImportRequest(
                SourceDocumentId,
                otherUserPayload.RootElement.Clone()),
            cancellationToken);

        var storedStatement = await dbContext.Trading212PdfStatements
            .SingleAsync(
                item => item.UserId == UserId,
                cancellationToken);

        var storedTransactions = await dbContext.Trading212Transactions
            .Where(item => item.UserId == UserId)
            .ToListAsync(cancellationToken);

        firstCount.Should().Be(1);
        updatedCount.Should().Be(1);

        storedStatement.SourceDocumentId.Should().Be(SourceDocumentId);
        storedStatement.DataJson.Should().Be(
            updatedPayload.RootElement.GetRawText());

        storedTransactions.Should().ContainSingle();
        storedTransactions[0].Instrument.Should().Be("MSFT");

        (await dbContext.Trading212PdfStatements.CountAsync(
            cancellationToken)).Should().Be(2);

        (await dbContext.Trading212Transactions.CountAsync(
            cancellationToken)).Should().Be(2);
    }

    [Fact]
    public async Task ImportAsync_ShouldRejectMissingParserSections()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        var service = CreateService(dbContext);

        using var payload = JsonDocument.Parse(
            """{"investTransactions":[]}""");

        var request = new Trading212StatementImportRequest(
            "document-002",
            payload.RootElement.Clone());

        var act = () => service.ImportAsync(
            UserId,
            request,
            cancellationToken);

        await act.Should().ThrowAsync<ArgumentException>();

        (await dbContext.Trading212PdfStatements.CountAsync(
            cancellationToken)).Should().Be(0);
    }

    private static string CreatePayload(string symbol)
    {
        return $$"""
        {
          "investTransactions": [
            {
              "records": [
                {
                  "execution_date": "2026-01-10 10:00:00",
                  "instrument": "{{symbol}}",
                  "isin": "US0378331005",
                  "order_id": "ORDER-001",
                  "direction": "Buy",
                  "quantity": "1",
                  "execution_price": "100",
                  "execution_value": "100",
                  "order_type": "Market",
                  "execution_venue": "NASDAQ",
                  "session": "Regular",
                  "exchange_rate": "1",
                  "exchange_fee": "0",
                  "exchange_and_government_taxes": "0",
                  "return_value": "0",
                  "final_value": "100"
                }
              ]
            }
          ],
          "investPositions": [],
          "investCashTransactions": [],
          "dividends": [],
          "cryptoTransactions": [],
          "cryptoPositions": [],
          "cryptoCashTransactions": []
        }
        """;
    }
}