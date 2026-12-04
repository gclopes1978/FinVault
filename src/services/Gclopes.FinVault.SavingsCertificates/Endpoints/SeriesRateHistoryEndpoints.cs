using Gclopes.FinVault.SavingsCertificates.Data;
using Gclopes.FinVault.SavingsCertificates.DTO;
using Microsoft.EntityFrameworkCore;

namespace Gclopes.FinVault.SavingsCertificates.Endpoints;

// Lets the historical monthly base rates published by the IGCP be imported and
// queried, so BaseSeriesStrategy can calculate each quarter with the rate that was
// actually in force at the time instead of a single constant snapshot rate.
// Source of truth: https://www.igcp.pt (technical sheets / monthly rate notices per series).
public static class SeriesRateHistoryEndpoints
{
    public static void MapSeriesRateHistoryEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/rate-history")
            .WithName("SeriesRateHistory")
            .RequireAuthorization();

        group.MapGet("/{series}", GetHistoryForSeriesAsync)
            .WithName("GetSeriesRateHistory")
            .Produces<List<SeriesRateHistoryDto>>(StatusCodes.Status200OK);

    }

    private static async Task<IResult> GetHistoryForSeriesAsync(string series, SavingsBondDbContext db, CancellationToken ct)
    {
        var history = await db.SeriesRateHistories
            .Where(r => r.Series == series)
            .OrderBy(r => r.EffectiveMonth)
            .Select(r => new SeriesRateHistoryDto(r.Series, r.EffectiveMonth, r.BaseRate))
            .ToListAsync(ct);

        return Results.Ok(history);
    }
}
