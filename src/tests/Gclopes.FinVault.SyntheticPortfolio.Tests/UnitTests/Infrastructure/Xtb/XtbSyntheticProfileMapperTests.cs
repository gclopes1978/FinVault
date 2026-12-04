using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Xtb;
using Gclopes.FinVault.SyntheticPortfolio.Models.Xtb;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Infrastructure.Xtb;

public sealed class XtbSyntheticProfileMapperTests
{
    [Fact]
    public void Map_ValidExtractionResult_ReturnsSyntheticProfile()
    {
        // Arrange
        var extractionResult = new XtbExtractionResult(
            10,
            20,
            5,
            [
                new XtbPositionGroup("ETF", "Product 1", "Buy", 6),
                new XtbPositionGroup("ETC", "Product 2", "Sell", 4)
            ],
            [
                new XtbPositionGroup("ETF", "Product 1", "Buy", 5)
            ],
            [
                new XtbCashOperationGroup("Deposit", "ETF", "Product 1", 12),
                new XtbCashOperationGroup("Transfer", "Other", "Product 2", 8)
            ]);

        // Act
        var result = XtbSyntheticProfileMapper.Map(extractionResult);

        // Assert
        result.TotalClosedPositions.Should().Be(10);
        result.TotalOpenPositions.Should().Be(5);
        result.TotalCashOperations.Should().Be(20);

        result.ClosedPositions.Should().HaveCount(2);
        result.OpenPositions.Should().ContainSingle();
        result.CashOperations.Should().HaveCount(2);

        result.ClosedPositions[0].Product.Should().Be("Product 1");
        result.CashOperations[0].OperationType.Should().Be("Deposit");
    }

    [Fact]
    public void Map_ValidExtractionResult_CreatesIndependentCollections()
    {
        // Arrange
        var closedPositions = new List<XtbPositionGroup>
        {
            new("ETF", "Product 1", "Buy", 3)
        };

        var extractionResult = new XtbExtractionResult(
            3,
            0,
            0,
            closedPositions,
            [],
            []);

        // Act
        var result = XtbSyntheticProfileMapper.Map(extractionResult);

        // Assert
        result.ClosedPositions.Should().NotBeSameAs(closedPositions);

        closedPositions.Add(
            new XtbPositionGroup("ETC", "Product 2", "Sell", 2));

        result.ClosedPositions.Should().ContainSingle();
    }

    [Fact]
    public void Map_NullExtractionResult_ThrowsArgumentNullException()
    {
        // Act
        var act = () => XtbSyntheticProfileMapper.Map(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}