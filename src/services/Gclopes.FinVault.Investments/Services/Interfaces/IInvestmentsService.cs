using Gclopes.FinVault.Investments.DTO;

namespace Gclopes.FinVault.Investments.Services.Interfaces;

public interface IInvestmentsService
{
    Task<List<PortfolioDto>> GetPortfolioAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<List<TransactionDto>> GetPortfolioHistoryAsync(
        string userId,
        CancellationToken cancellationToken = default);

    Task<int> ImportXtbExcelAsync(
        string userId,
        Stream xlsxStream,
        CancellationToken cancellationToken = default);

    Task<int> ImportTrading212StatementAsync(
        string userId,
        Trading212StatementImportRequest request,
        CancellationToken cancellationToken = default);
}