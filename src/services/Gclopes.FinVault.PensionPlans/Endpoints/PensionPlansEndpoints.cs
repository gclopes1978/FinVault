using Gclopes.FinVault.PensionPlans.Endpoints.DTO;
using Gclopes.FinVault.PensionPlans.Data;
using Gclopes.FinVault.PensionPlans.Services.Interfaces;
using System.Security.Claims;

namespace Gclopes.FinVault.PensionPlans.Endpoints;

public static class PensionPlansEndpoints
{
    public static void MapPensionPlansEndpoints(this IEndpointRouteBuilder app)
    {
        // GET is intended for authenticated end users (e.g. the Angular frontend showing
        // the pension plan statement to the logged-in owner), so it stays behind the JWT
        // bearer authentication configured in Program.cs.
        var movements = app.MapGroup("/api/pension-plans/movements");

        static async Task<IResult> GetAllMovements<T>(
            Func<string, Task<IEnumerable<T>>> serviceCall,
            string userId) =>
            Results.Ok(await serviceCall(userId));

        movements.MapGet("/funds", (ClaimsPrincipal user, IPensionFundService s) =>
                GetAllMovements(s.GetAllMovementsAsync, user.GetRequiredOwnerId()))
             .WithName("GetPensionFundMovements")
             .WithTags("PensionFundMovements")
             .RequireAuthorization();

        movements.MapGet("/insurance", (ClaimsPrincipal user, IPensionInsuranceService s) =>
                GetAllMovements(s.GetAllMovementsAsync, user.GetRequiredOwnerId()))
             .WithName("GetPensionInsuranceMovements")
             .WithTags("PensionInsuranceMovements")
             .RequireAuthorization();

        movements.MapPost("/funds", ImportFundMovementsAsync)
                 .WithName("ImportPensionFundMovements")
                 .WithTags("PensionFundMovements")
                 .RequireAuthorization("PdfParser");

        movements.MapPost("/insurance", ImportInsuranceMovementsAsync)
                 .WithName("ImportPensionInsuranceMovements")
                 .WithTags("PensionInsuranceMovements")
                 .RequireAuthorization("PdfParser");
    }

    private static async Task<IResult> ImportFundMovementsAsync(
        PdfParserImportRequest<PensionFundMovementDto> request,
        ClaimsPrincipal user,
        IPensionFundService movementService)
    {
        if (string.IsNullOrWhiteSpace(request.SourceDocumentId) || request.Data is null)
        {
            return Results.BadRequest("Request must contain sourceDocumentId and data.");
        }

        try
        {
            var result = await movementService.ImportFundMovementsAsync(
                user.GetRequiredOwnerId(),
                request.Data);
            return Results.Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            // Business/validation errors (e.g. a malformed movement) -> 400, with the
            // reason surfaced to the caller so the pipeline can log it usefully.
            return Results.BadRequest(ex.Message);
        }
        catch (Exception)
        {
            // Unexpected errors are also caught by GlobalExceptionHandler, but returning
            // a generic Problem here keeps behaviour explicit and consistent with the
            // CurrentAccount service's MovementEndpoints.
            return Results.Problem("An unexpected error occurred while importing movements.");
        }
    }

    private static async Task<IResult> ImportInsuranceMovementsAsync(
        PdfParserImportRequest<List<PensionInsuranceMovementDto>> request,
        ClaimsPrincipal user,
        IPensionInsuranceService movementService)
    {
        if (string.IsNullOrWhiteSpace(request.SourceDocumentId) ||
            request.Data is null ||
            request.Data.Count == 0)
        {
            return Results.BadRequest("Request must contain sourceDocumentId and at least one movement in data.");
        }

        try
        {
            var result = await movementService.ImportMovementsAsync(
                user.GetRequiredOwnerId(),
                request.Data);
            return Results.Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            // Business/validation errors (e.g. a malformed movement) -> 400, with the
            // reason surfaced to the caller so the pipeline can log it usefully.
            return Results.BadRequest(ex.Message);
        }
        catch (Exception)
        {
            // Unexpected errors are also caught by GlobalExceptionHandler, but returning
            // a generic Problem here keeps behaviour explicit and consistent with the
            // CurrentAccount service's MovementEndpoints.
            return Results.Problem("An unexpected error occurred while importing movements.");
        }
    }
}
