using FluentAssertions;
using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Data.Entities;
using Gclopes.FinVault.Investments.Services.Implementations;
using Gclopes.FinVault.Investments.Tests.Data;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.Investments.Tests.Services;

public class InvestmentsServiceTests
{
    private const string UserId = "user-001";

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

    private static Trading212PdfStatement CreateStatement()
    {
        return new Trading212PdfStatement
        {
            Id = 1,
            UserId = UserId,
            SourceDocumentId = "document-001",
            DataJson = "{}",
            ImportedAtUtc = DateTime.UtcNow
        };
    }

    private static Trading212CryptoPosition CreateCryptoPosition(
        int id,
        string symbol,
        string quantity,
        string openPrice,
        string currentPrice,
        string value)
    {
        return new Trading212CryptoPosition
        {
            Id = id,
            UserId = UserId,
            Trading212PdfStatementId = 1,
            CreatedAtUtc = DateTime.UtcNow,
            AssetSymbol = symbol,
            AssetName = symbol,
            Quantity = quantity,
            OpenPrice = openPrice,
            CurrentPrice = currentPrice,
            Value = value
        };
    }

    [Fact]
    public async Task GetPortfolioAsync_ShouldReturnCryptoPosition_WhenCryptoPositionExists()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        dbContext.Trading212PdfStatements.Add(CreateStatement());

        dbContext.Trading212CryptoPositions.Add(
            CreateCryptoPosition(
                1,
                "BTC",
                "0,5",
                "60000",
                "65000",
                "32500"));

        await dbContext.SaveChangesAsync(cancellationToken);

        var service = new PortfolioService(dbContext);

        var result = await service.GetPortfolioAsync(
            UserId,
            cancellationToken);

        result.Should().ContainSingle();

        var position = result.Single();

        position.Symbol.Should().Be("BTC");
        position.Source.Should().Be(BrokerSource.Trading212.ToString());
        position.AssetClass.Should().Be(AssetClass.Crypto);
        position.Quantity.Should().Be(0.5m);
        position.AverageCost.Should().Be(60000m);
        position.CurrentPrice.Should().Be(65000m);
        position.CurrentValue.Should().Be(32500m);
    }

    [Fact]
    public async Task GetPortfolioAsync_ShouldReturnRemainingQuantity_WhenCryptoPositionIsPartiallySold()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        dbContext.Trading212PdfStatements.Add(CreateStatement());

        dbContext.Trading212CryptoPositions.Add(
            CreateCryptoPosition(
                1,
                "BTC",
                "0,6",
                "60000",
                "70000",
                "42000"));

        await dbContext.SaveChangesAsync(cancellationToken);

        var service = new PortfolioService(dbContext);

        var result = await service.GetPortfolioAsync(
            UserId,
            cancellationToken);

        result.Should().ContainSingle();

        var position = result.Single();

        position.Symbol.Should().Be("BTC");
        position.Quantity.Should().Be(0.6m);
        position.AverageCost.Should().Be(60000m);
    }

    [Fact]
    public async Task GetPortfolioAsync_ShouldNotReturnPosition_WhenCryptoIsFullySold()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        dbContext.Trading212PdfStatements.Add(CreateStatement());

        await dbContext.SaveChangesAsync(cancellationToken);

        var service = new PortfolioService(dbContext);

        var result = await service.GetPortfolioAsync(
            UserId,
            cancellationToken);

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPortfolioAsync_ShouldReturnIndependentPositions_WhenMultipleCryptosExist()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        dbContext.Trading212PdfStatements.Add(CreateStatement());

        dbContext.Trading212CryptoPositions.AddRange(
            CreateCryptoPosition(
                1,
                "BTC",
                "0,5",
                "60000",
                "65000",
                "32500"),
            CreateCryptoPosition(
                2,
                "ETH",
                "2",
                "3000",
                "3500",
                "7000"));

        await dbContext.SaveChangesAsync(cancellationToken);

        var service = new PortfolioService(dbContext);

        var result = await service.GetPortfolioAsync(
            UserId,
            cancellationToken);

        result.Should().HaveCount(2);

        var bitcoin = result.Single(x => x.Symbol == "BTC");

        bitcoin.AssetClass.Should().Be(AssetClass.Crypto);
        bitcoin.Quantity.Should().Be(0.5m);
        bitcoin.AverageCost.Should().Be(60000m);

        var ethereum = result.Single(x => x.Symbol == "ETH");

        ethereum.AssetClass.Should().Be(AssetClass.Crypto);
        ethereum.Quantity.Should().Be(2m);
        ethereum.AverageCost.Should().Be(3000m);
    }

    [Fact]
    public async Task GetPortfolioAsync_ShouldUsePositionOpenPrice_WhenPositionExists()
    {
        await using var dbContext = await CreateDbContextAsync();
        var cancellationToken = TestContext.Current.CancellationToken;

        dbContext.Trading212PdfStatements.Add(CreateStatement());

        dbContext.Trading212CryptoPositions.Add(
            CreateCryptoPosition(
                1,
                "BTC",
                "1,5",
                "70000",
                "90000",
                "135000"));

        await dbContext.SaveChangesAsync(cancellationToken);

        var service = new PortfolioService(dbContext);

        var result = await service.GetPortfolioAsync(
            UserId,
            cancellationToken);

        result.Should().ContainSingle();

        var position = result.Single();

        position.Quantity.Should().Be(1.5m);
        position.AverageCost.Should().Be(70000m);
        position.AssetClass.Should().Be(AssetClass.Crypto);
    }
}