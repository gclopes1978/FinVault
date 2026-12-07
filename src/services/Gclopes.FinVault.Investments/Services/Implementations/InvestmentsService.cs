using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Services.Interfaces;

namespace Gclopes.FinVault.Investments.Services.Implementations;

public sealed class InvestmentsService(
    IPortfolioService portfolioService,
    IPortfolioHistoryService portfolioHistoryService,
    IXtbImportService xtbImportService,
    ITrading212ImportService trading212ImportService)
    : IInvestmentsService
{
    public Task<List<PortfolioDto>> GetPortfolioAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return portfolioService.GetPortfolioAsync(
            userId,
            cancellationToken);
    }

    public Task<List<TransactionDto>> GetPortfolioHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default)
    {
        return portfolioHistoryService.GetPortfolioHistoryAsync(
            userId,
            cancellationToken);
    }

    public Task<int> ImportXtbExcelAsync(
        string userId,
        Stream xlsxStream,
        CancellationToken cancellationToken = default)
    {
        return xtbImportService.ImportAsync(
            userId,
            xlsxStream,
            cancellationToken);
    }

    public Task<int> ImportTrading212StatementAsync(
        string userId,
        Trading212StatementImportRequest request,
        CancellationToken cancellationToken = default)
    {
        return trading212ImportService.ImportAsync(
            userId,
            request,
            cancellationToken);
    }
}