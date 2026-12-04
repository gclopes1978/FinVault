using System.Diagnostics;
using System.Text.Json;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Infrastructure.PdfExtraction;

/// <summary>
/// Executes the isolated Python PDF extraction process.
/// </summary>
public sealed class PythonPdfExtractionService(
    IOptions<SyntheticPortfolioOptions> options) : IPdfExtractionService
{
    private readonly SyntheticPortfolioOptions _options = options.Value;

    /// <inheritdoc />
    public async Task<PdfExtractionResult> ExtractAsync(
        string filePath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var absoluteFilePath = ValidateInputFile(filePath);

        var scriptPath = GetRequiredFilePath(
            _options.PdfParserScriptPath,
            "The Python PDF parser script was not found.");

        var pythonExecutable = GetRequiredFilePath(
            _options.PythonExecutable,
            "The configured Python executable was not found.");

        var output = await ExecuteParserAsync(
            absoluteFilePath,
            scriptPath,
            pythonExecutable,
            cancellationToken);

        return ParseResult(output);
    }

    private string ValidateInputFile(string filePath)
    {
        if (!string.Equals(
                Path.GetExtension(filePath),
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Only PDF files are supported.",
                nameof(filePath));
        }

        var absoluteFilePath = Path.GetFullPath(filePath);
        var inputDirectory = Path.GetFullPath(_options.InputDirectory);

        var relativePath = Path.GetRelativePath(
            inputDirectory,
            absoluteFilePath);

        if (Path.IsPathRooted(relativePath) ||
            relativePath == ".." ||
            relativePath.StartsWith(
                $"..{Path.DirectorySeparatorChar}",
                StringComparison.Ordinal))
        {
            throw new UnauthorizedAccessException(
                "The PDF document is outside the configured input directory.");
        }

        if (!File.Exists(absoluteFilePath))
        {
            throw new FileNotFoundException(
                "The PDF document was not found.",
                absoluteFilePath);
        }

        var fileInfo = new FileInfo(absoluteFilePath);

        if (fileInfo.Length > _options.MaxPdfSizeBytes)
        {
            throw new InvalidOperationException(
                "The PDF document exceeds the configured maximum size.");
        }

        return absoluteFilePath;
    }

    private static string GetRequiredFilePath(
        string filePath,
        string errorMessage)
    {
        var absolutePath = Path.GetFullPath(filePath);

        if (!File.Exists(absolutePath))
        {
            throw new FileNotFoundException(
                errorMessage,
                absolutePath);
        }

        return absolutePath;
    }

    private async Task<string> ExecuteParserAsync(
        string pdfPath,
        string scriptPath,
        string pythonExecutable,
        CancellationToken cancellationToken)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = pythonExecutable,
            WorkingDirectory = Path.GetDirectoryName(scriptPath)!,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add(scriptPath);
        startInfo.ArgumentList.Add(pdfPath);

        using var process = new Process
        {
            StartInfo = startInfo
        };

        using var timeoutCts = new CancellationTokenSource(
            TimeSpan.FromSeconds(_options.PdfExtractionTimeoutSeconds));

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationToken,
            timeoutCts.Token);

        var processCancellationToken = linkedCts.Token;

        if (!process.Start())
        {
            throw new InvalidOperationException(
                "Failed to start the Python PDF extraction process.");
        }

        using var cancellationRegistration = processCancellationToken.Register(
            () => KillProcess(process));

        var outputTask = process.StandardOutput.ReadToEndAsync(
            processCancellationToken);

        var errorTask = process.StandardError.ReadToEndAsync(
            processCancellationToken);

        try
        {
            await process.WaitForExitAsync(processCancellationToken);
        }
        catch (OperationCanceledException)
            when (timeoutCts.IsCancellationRequested &&
                  !cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(
                $"PDF extraction exceeded the configured timeout of " +
                $"{_options.PdfExtractionTimeoutSeconds} seconds.");
        }

        var output = await outputTask;
        await errorTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                "PDF extraction failed. Check the parser diagnostics.");
        }

        return output;
    }

    private static void KillProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
            // The process may have exited concurrently.
        }
    }

    private static PdfExtractionResult ParseResult(string output)
    {
        using var document = JsonDocument.Parse(output);
        var root = document.RootElement;

        if (!root.TryGetProperty("documentType", out var documentType) ||
            !root.TryGetProperty("data", out var data))
        {
            throw new InvalidOperationException(
                "The Python PDF parser returned an invalid JSON response.");
        }

        return new PdfExtractionResult(
            documentType.GetString()
                ?? throw new InvalidOperationException(
                    "The document type is missing."),
            data.GetRawText());
    }
}