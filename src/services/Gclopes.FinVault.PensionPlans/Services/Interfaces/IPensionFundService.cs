using Gclopes.FinVault.PensionPlans.Endpoints.DTO;

namespace Gclopes.FinVault.PensionPlans.Services.Interfaces;

public interface IPensionFundService
{
    Task<ImportFundPensionMovementResponse> ImportFundMovementsAsync(string userId, PensionFundMovementDto movement);
    Task<IEnumerable<PensionFundMovementResponse>> GetAllMovementsAsync(string userId);
}
