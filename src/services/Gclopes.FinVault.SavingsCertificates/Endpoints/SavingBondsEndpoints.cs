using Gclopes.FinVault.SavingsCertificates.Data;
using Gclopes.FinVault.SavingsCertificates.Data.Entities;
using Gclopes.FinVault.SavingsCertificates.DTO;
using Gclopes.FinVault.SavingsCertificates.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Gclopes.FinVault.SavingsCertificates.Endpoints;

public static class SavingsBondsEndpoints
{
    public static void MapSavingsBondsEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/savings-bonds")
            .WithName("SavingsBonds")
            .RequireAuthorization();

        group.MapGet("/", (ClaimsPrincipal user, SavingsBondDbContext db, IInterestCalculationService calcService, CancellationToken ct) =>
                GetAllBondsAsync(user.GetRequiredOwnerId(), db, calcService, ct))
            .WithName("GetAllBonds")
            .Produces<List<SavingsBondResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}/valuation", (Guid id, ClaimsPrincipal user, SavingsBondDbContext db, IInterestCalculationService calcService, CancellationToken ct) =>
                GetBondValuationAsync(user.GetRequiredOwnerId(), id, db, calcService, ct))
            .WithName("GetBondValuation")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", (SavingsBondCreateDto dto, ClaimsPrincipal user, SavingsBondDbContext db, CancellationToken ct) =>
                CreateBondAsync(user.GetRequiredOwnerId(), dto, db, ct))
            .WithName("CreateSavingsBond")
            .Produces<SavingsBond>(StatusCodes.Status201Created);

        group.MapDelete("/{id:guid}", (Guid id, ClaimsPrincipal user, SavingsBondDbContext db, CancellationToken ct) =>
                DeleteBondAsync(user.GetRequiredOwnerId(), id, db, ct))
            .WithName("DeleteSavingsBond")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetAllBondsAsync(string userId, SavingsBondDbContext db, IInterestCalculationService calcService, CancellationToken ct)
    {
        var bonds = await db.SavingsBonds
            .Where(bond => bond.UserId == userId)
            .ToListAsync(ct);

        var result = new List<SavingsBondResponseDto>(bonds.Count);
        foreach (var bond in bonds)
        {
            var accumulatedInterest = await calcService.CalculateCurrentValueAsync(bond, ct);
            result.Add(new SavingsBondResponseDto(
                bond.Id,
                bond.Series,
                bond.BaseRate,
                bond.SubscriptionDate,
                bond.UnitValue,
                bond.Quantity,
                accumulatedInterest
            ));
        }

        return Results.Ok(result);
    }

    private static async Task<IResult> GetBondValuationAsync(
        string userId,
        Guid id,
        SavingsBondDbContext db,
        IInterestCalculationService calcService,
        CancellationToken ct)
    {
        var bond = await db.SavingsBonds
            .FirstOrDefaultAsync(bond => bond.Id == id && bond.UserId == userId, ct);
        if (bond is null) return Results.NotFound(new { message = "Bond not found" });

        var currentValue = await calcService.CalculateCurrentValueAsync(bond, ct);

        return Results.Ok(new
        {
            bond.Id,
            bond.Series,
            CurrentValue = currentValue,
            CalculationDate = DateTime.UtcNow
        });
    }

    private static async Task<IResult> CreateBondAsync(string userId, SavingsBondCreateDto dto, SavingsBondDbContext db, CancellationToken ct)
    {
        // Map the DTO to the entity
        var bond = new SavingsBond
        {
            Id = Guid.NewGuid(), // Generate the ID here
            UserId = userId,
            Series = dto.Series,
            BaseRate = dto.BaseRate,
            SubscriptionDate = dto.SubscriptionDate,
            UnitValue = dto.UnitValue,
            Quantity = dto.Quantity
        };

        db.SavingsBonds.Add(bond);
        await db.SaveChangesAsync(ct);

        return Results.Created($"/api/savings-bonds/{bond.Id}", bond);
    }

    private static async Task<IResult> DeleteBondAsync(string userId, Guid id, SavingsBondDbContext db, CancellationToken ct)
    {
        var bond = await db.SavingsBonds
            .FirstOrDefaultAsync(bond => bond.Id == id && bond.UserId == userId, ct);
        if (bond is null) return Results.NotFound();

        db.SavingsBonds.Remove(bond);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }
}
