using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.Data.Entities;
using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Gclopes.FinVault.Investments.Services.Implementations;

public sealed class PortfolioService(
    FinVaultInvestmentsDb dbContext) : IPortfolioService
{
    public async Task<List<PortfolioDto>> GetPortfolioAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var positions = await CalculateXtbPositionsAsync(
            userId,
            cancellationToken);

        var latestStatement = await dbContext.Trading212PdfStatements
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.ImportedAtUtc)
            .ThenByDescending(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (latestStatement is not null)
        {
            var trading212Positions = await CalculateTrading212PositionsAsync(
                userId,
                latestStatement.Id,
                cancellationToken);

            var cryptoPositions = await CalculateTrading212CryptoPositionsAsync(
                userId,
                latestStatement.Id,
                cancellationToken);

            positions.AddRange(trading212Positions);
            positions.AddRange(cryptoPositions);
        }

        return [.. positions.Select(MapToDto)];
    }

    private async Task<List<Position>> CalculateXtbPositionsAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var positions = await dbContext.XtbOpenPositions
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        return [.. positions
            .Where(x => !string.IsNullOrWhiteSpace(x.Ticker))
            .GroupBy(x => x.Ticker)
            .Select(group =>
            {
                var totalVolume = group.Sum(x => x.Volume);

                return new Position
                {
                    UserId = userId,
                    Symbol = group.Key,
                    Source = BrokerSource.XTB,
                    Quantity = totalVolume,
                    AverageCost = totalVolume == 0
                        ? 0
                        : group.Sum(x => x.Volume * x.OpenPrice) / totalVolume,
                    CurrentPrice = group.First().CurrentPrice,
                    LastUpdated = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
            })];
    }

    private async Task<List<Position>> CalculateTrading212PositionsAsync(
        string userId,
        int statementId,
        CancellationToken cancellationToken)
    {
        var positions = await dbContext.Trading212Positions
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statementId)
            .ToListAsync(cancellationToken);

        return [.. positions
            .Where(x => !string.IsNullOrWhiteSpace(x.Instrument))
            .Select(x => new Position
            {
                UserId = userId,
                Symbol = x.Instrument!,
                Isin = x.Isin,
                Source = BrokerSource.Trading212,
                Quantity = ParseDecimal(x.Quantity),
                AverageCost = ParseDecimal(x.AveragePrice),
                CurrentPrice = ParseDecimal(x.CurrentPrice),
                LastUpdated = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            })];
    }

    private async Task<List<Position>> CalculateTrading212CryptoPositionsAsync(
        string userId,
        int statementId,
        CancellationToken cancellationToken)
    {
        var positions = await dbContext.Trading212CryptoPositions
            .AsNoTracking()
            .Where(x =>
                x.UserId == userId &&
                x.Trading212PdfStatementId == statementId)
            .ToListAsync(cancellationToken);

        return [.. positions
            .Where(x => !string.IsNullOrWhiteSpace(x.AssetSymbol))
            .Select(x => new Position
            {
                UserId = userId,
                Symbol = x.AssetSymbol!,
                Source = BrokerSource.Trading212,
                AssetClass = AssetClass.Crypto,
                Quantity = ParseDecimal(x.Quantity),
                AverageCost = ParseDecimal(x.OpenPrice),
                CurrentPrice = ParseDecimal(x.CurrentPrice),
                LastUpdated = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            })];
    }

    private static PortfolioDto MapToDto(Position position)
    {
        return new PortfolioDto
        {
            Id = position.Id,
            Symbol = position.Symbol,
            Isin = position.Isin,
            Source = position.Source.ToString(),
            AssetClass = position.AssetClass,
            Quantity = position.Quantity,
            AverageCost = position.AverageCost,
            CurrentPrice = position.CurrentPrice,
            CurrentValue = position.CurrentValue,
            LastUpdated = position.LastUpdated
        };
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        var normalized = new string(
            [.. value.Trim().Where(c => char.IsDigit(c) || c is ',' or '.' or '-')]);

        if (string.IsNullOrWhiteSpace(normalized))
            return 0m;

        var lastComma = normalized.LastIndexOf(',');
        var lastDot = normalized.LastIndexOf('.');

        if (lastComma >= 0 && lastDot >= 0)
        {
            if (lastComma > lastDot)
            {
                normalized = normalized.Replace(".", "");
                normalized = normalized.Replace(',', '.');
            }
            else
            {
                normalized = normalized.Replace(",", "");
            }
        }
        else if (lastComma >= 0)
        {
            normalized = normalized.Replace(',', '.');
        }

        return decimal.TryParse(
            normalized,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var result)
                ? result
                : 0m;
    }
}