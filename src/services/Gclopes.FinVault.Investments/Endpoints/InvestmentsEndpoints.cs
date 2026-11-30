using Gclopes.FinVault.Investments.Services.Interfaces;
using Gclopes.FinVault.Investments.DTO;
using Gclopes.FinVault.Investments.Data;
using System.Security.Claims;

namespace Gclopes.FinVault.Investments.Endpoints;

public static class InvestmentsEndpoints
{
    public static void MapInvestmentsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/investments")
            .WithName("Investments")
            .RequireAuthorization();

        group.MapPost("/import/xtb", ImportXtbAsync)
            .WithName("ImportXtbExcel")
            .DisableAntiforgery()
            .Produces<ImportResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/import/trading212", ImportTrading212Async)
            .WithName("ImportTrading212PdfStatement")
            .RequireAuthorization("PdfParser")
            .DisableAntiforgery()
            .Produces<ImportResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/portfolio", GetPortfolioAsync)
            .WithName("GetPortfolio")
            .Produces<List<object>>(StatusCodes.Status200OK);

        group.MapGet("/portfolio/history", GetPortfolioHistoryAsync)
            .WithName("GetPortfolioHistory")
            .Produces<List<object>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> ImportTrading212Async(
    Trading212StatementImportRequest request,
    ClaimsPrincipal user,
    IInvestmentsService investmentsService,
    ILogger<Program> logger,
    CancellationToken cancellationToken)
    {
        try
        {
            var importedCount = await investmentsService.ImportTrading212StatementAsync(
                user.GetRequiredOwnerId(),
                request,
                cancellationToken);

            return Results.Ok(new ImportResponse { ImportedRecords = importedCount });
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning(ex, "Invalid Trading 212 PDF statement payload.");
            return Results.BadRequest(new { message = ex.Message });
        }
    }

    private static async Task<IResult> ImportXtbAsync(
        IFormFile file,
        ClaimsPrincipal user,
        IInvestmentsService investmentsService,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        return await HandleExcelImportAsync(
        file,
        (stream, token) => investmentsService.ImportXtbExcelAsync(
            user.GetRequiredOwnerId(),
            stream,
            token),
        "XTB",
        logger,
        cancellationToken);
    }

    private static async Task<IResult> HandleExcelImportAsync(
        IFormFile file,
        Func<Stream, CancellationToken, Task<int>> importFunction,
        string sourceName,
        ILogger<Program> logger,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return Results.BadRequest(new { message = "No file uploaded" });
        }

        try
        {
            using var stream = file.OpenReadStream();

            var importedCount = await importFunction(
                stream,
                cancellationToken);

            return Results.Ok(
                new ImportResponse
                {
                    ImportedRecords = importedCount
                });
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Error importing {SourceName} Excel",
                sourceName);

            return Results.BadRequest(
                new { message = ex.Message });
        }
    }


    private static async Task<IResult> GetPortfolioAsync(
        ClaimsPrincipal user,
        IInvestmentsService investmentsService,
        CancellationToken cancellationToken)
    {
        var portfolio = await investmentsService.GetPortfolioAsync(
            user.GetRequiredOwnerId(),
            cancellationToken);
        return Results.Ok(portfolio);
    }

    private static async Task<IResult> GetPortfolioHistoryAsync(
        ClaimsPrincipal user,
        IInvestmentsService investmentsService,
        CancellationToken cancellationToken)
    {
        var history = await investmentsService.GetPortfolioHistoryAsync(
            user.GetRequiredOwnerId(),
            cancellationToken);
        return Results.Ok(history);
    }
    
}

public class ImportResponse
{
    public int ImportedRecords { get; set; }
}