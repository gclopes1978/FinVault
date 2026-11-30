namespace Gclopes.FinVault.PensionPlans.Endpoints.DTO;

// Property names use PascalCase and bind to the parser's camel-case JSON keys using
// ASP.NET Core's default case-insensitive JSON property matching.
public record PensionInsuranceMovementDto(
    string Movement,
    string? Receipt,
    DateTime Date,
    decimal? Debit,
    decimal? Credit,
    decimal Balance
);
