using Gclopes.FinVault.Investments.Data;
using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.Investments.Services.Implementations;

public sealed class PortfolioHistoryService(
    FinVaultInvestmentsDb dbContext) : IPortfolioHistoryService
{
    public async Task<List<TransactionDto>> GetPortfolioHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        var xtbTransactions = await dbContext.XtbTransactions
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        var trading212Transactions = await dbContext.Trading212Transactions
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(cancellationToken);

        var xtbDtos = xtbTransactions.Select(x => new TransactionDto
        {
            Id = x.Id.ToString(),
            Symbol = x.Ticker,
            Type = x.Type.ToUpperInvariant(),
            Quantity = 0,
            Price = 0,
            Total = Math.Abs(x.Amount),
            Source = BrokerSource.XTB,
            TransactionDate = x.TransactionDate
        });

        var trading212Dtos = trading212Transactions.Select(x => new TransactionDto
        {
            Id = x.OrderId ?? string.Empty,
            Symbol = x.Instrument ?? string.Empty,
            Type = x.Direction?.ToUpperInvariant() ?? string.Empty,
            Quantity = ParseDecimal(x.Quantity),
            Price = ParseDecimal(x.ExecutionPrice),
            Total = Math.Abs(ParseDecimal(x.FinalValue)),
            Source = BrokerSource.Trading212,
            TransactionDate = ParseDate(x.ExecutionDate)
        });

        return [.. xtbDtos
            .Concat(trading212Dtos)
            .OrderByDescending(x => x.TransactionDate)];
    }

    private static decimal ParseDecimal(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;

        var cleaned = value
            .Replace("€", "")
            .Replace("$", "")
            .Replace("£", "")
            .Replace("p", "")
            .Replace(" ", "")
            .Trim();

        if (decimal.TryParse(
            cleaned,
            System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.InvariantCulture,
            out var result))
        {
            return result;
        }

        if (decimal.TryParse(
            cleaned,
            System.Globalization.NumberStyles.Number,
            new System.Globalization.CultureInfo("pt-PT"),
            out result))
        {
            return result;
        }

        return 0m;
    }

    private static DateTime ParseDate(string? value)
    {
        return DateTime.TryParse(
            value,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out var result)
                ? result
                : DateTime.MinValue;
    }
}