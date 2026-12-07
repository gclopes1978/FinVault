namespace Gclopes.FinVault.Investments.Services.Interfaces;

public interface IXtbImportService
{
    Task<int> ImportAsync(
        string userId,
        Stream xlsxStream,
        CancellationToken cancellationToken = default);
}