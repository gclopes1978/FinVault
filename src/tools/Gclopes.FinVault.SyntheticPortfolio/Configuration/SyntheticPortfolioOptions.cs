namespace Gclopes.FinVault.SyntheticPortfolio.Configuration;

/// <summary>
/// Defines configuration options for synthetic portfolio generation.
/// </summary>
public sealed class SyntheticPortfolioOptions
{
    public const string SectionName = "SyntheticPortfolio";
    public long MaxPdfSizeBytes { get; set; } = 20 * 1024 * 1024;

    public string OllamaBaseUrl { get; set; } = "http://localhost:11434";

    public string OllamaModel { get; set; } = "qwen3:4b";

    public string InputDirectory { get; set; } = "Data/input";

    public string OutputDirectory { get; set; } = "Data/output";

    public int HistoryMonths { get; set; } = 24;

    public string Culture { get; set; } = "pt-PT";

    public string DemoUserId { get; set; } = string.Empty;

    public bool SeedEnabled { get; set; }

    public string PythonExecutable { get; set; } = OperatingSystem.IsWindows()
        ? "src/services/Gclopes.FinVault.PdfParser/.venv/Scripts/python.exe"
        : "src/services/Gclopes.FinVault.PdfParser/.venv/bin/python";

    public string PdfParserScriptPath { get; set; } = "src/services/Gclopes.FinVault.PdfParser/synthetic_parser.py";

    public int PdfExtractionTimeoutSeconds { get; set; } = 120;

}