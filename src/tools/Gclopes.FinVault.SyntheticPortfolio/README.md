# SyntheticPortfolio demo seed

This tool reads the supported statement files from `Data/input`, extracts their structure, replaces financial values and identifying text with deterministic synthetic data, then seeds the CurrentAccount, PensionPlans, and Investments databases. It does not use `Data/output` as seed input and does not migrate databases; apply the existing migrations before running it.

The tool is restricted to the Development environment and is disabled by default. Configure a demo user and explicitly opt in before execution. Use environment variables or user secrets for connection strings; do not commit credentials.

PowerShell example (replace placeholders locally):

```powershell
$env:DOTNET_ENVIRONMENT = "Development"
$env:SyntheticPortfolio__SeedEnabled = "true"
$env:SyntheticPortfolio__DemoUserId = "<existing-demo-user-id>"
$env:ConnectionStrings__CurrentAccount = "<current-account-connection-string>"
$env:ConnectionStrings__PensionPlans = "<pension-plans-connection-string>"
$env:ConnectionStrings__Investments = "<investments-connection-string>"
dotnet run --project src\tools\Gclopes.FinVault.SyntheticPortfolio\Gclopes.FinVault.SyntheticPortfolio.csproj
```

If all three contexts share a database, `ConnectionStrings__DefaultConnection` can be used instead of the three named strings. The configured user ID must be the identity of the demo account used to view the seeded data.

Supported input folders are `current-account`, `Fundo PPR` (or `pension-fund`), `Seguro PPR` (or `pension-insurance`), `Trading212`, and `XTB`. A rerun for the same files and demo user is idempotent; unrelated database rows are not deleted. Trading212's same synthetic statement is updated in place on re-import.
