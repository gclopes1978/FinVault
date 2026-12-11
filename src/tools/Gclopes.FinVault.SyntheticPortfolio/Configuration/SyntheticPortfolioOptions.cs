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

    /// <summary>
    /// HTTP timeout for a single Ollama call. Generous because a model
    /// partially offloaded to CPU can be slow.
    /// </summary>
    public int OllamaTimeoutSeconds { get; set; } = 300;

    /// <summary>
    /// Context window requested from Ollama. Keep it small on low-VRAM GPUs.
    /// </summary>
    public int OllamaNumCtx { get; set; } = 8192;

    public double OllamaTemperature { get; set; } = 0.1;

    /// <summary>
    /// How long Ollama keeps the model loaded after a call (e.g. "10m").
    /// </summary>
    public string OllamaKeepAlive { get; set; } = "10m";

    /// <summary>
    /// When true, an LLM agent orchestrates the run; otherwise the classic
    /// deterministic orchestrator is used.
    /// </summary>
    public bool UseAgent { get; set; }

    public int AgentMaxIterations { get; set; } = 12;

    public int AgentTimeoutSeconds { get; set; } = 600;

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
