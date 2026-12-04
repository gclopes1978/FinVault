using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.PdfExtraction;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Infrastructure.PdfExtraction;

public sealed class PythonPdfExtractionServiceTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly string _inputDirectory;
    private readonly PythonPdfExtractionService _sut;

    public PythonPdfExtractionServiceTests()
    {
        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString("N"));

        _inputDirectory = Path.Combine(_testDirectory, "input");

        Directory.CreateDirectory(_inputDirectory);

        var options = new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            MaxPdfSizeBytes = 20 * 1024 * 1024,
            PdfExtractionTimeoutSeconds = 120
        };

        _sut = new PythonPdfExtractionService(
            Options.Create(options));
    }

    [Fact]
    public async Task ExtractAsync_FileIsNotPdf_ThrowsArgumentException()
    {
        // Arrange
        var filePath = Path.Combine(_inputDirectory, "statement.txt");

        // Act
        var act = () => _sut.ExtractAsync(
            filePath,
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<ArgumentException>()
            .WithMessage("*Only PDF files are supported.*");
    }

    [Fact]
    public async Task ExtractAsync_FileOutsideInputDirectory_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var filePath = Path.Combine(_testDirectory, "statement.pdf");

        // Act
        var act = () => _sut.ExtractAsync(
            filePath,
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task ExtractAsync_FileDoesNotExist_ThrowsFileNotFoundException()
    {
        // Arrange
        var filePath = Path.Combine(_inputDirectory, "missing.pdf");

        // Act
        var act = () => _sut.ExtractAsync(
            filePath,
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<FileNotFoundException>();
    }

    [Fact]
    public async Task ExtractAsync_FileExceedsMaximumSize_ThrowsInvalidOperationException()
    {
        // Arrange
        var filePath = Path.Combine(_inputDirectory, "large.pdf");

        await File.WriteAllBytesAsync(
            filePath,
            new byte[1024],
            CancellationToken.None);

        var options = new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            MaxPdfSizeBytes = 512
        };

        var service = new PythonPdfExtractionService(
            Options.Create(options));

        // Act
        var act = () => service.ExtractAsync(
            filePath,
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("*maximum size*");
    }

    [Fact]
    public async Task ExtractAsync_PythonReturnsValidJson_ReturnsParsedResult()
    {
        // Arrange
        var scriptPath = Path.Combine(_testDirectory, "parser.py");

        await File.WriteAllTextAsync(
            scriptPath,
            """
            import json

            print(json.dumps({
                "documentType": "bank_statement",
                "data": {"account": "synthetic"}
            }))
            """,
            CancellationToken.None);

        var pdfPath = Path.Combine(_inputDirectory, "statement.pdf");

        await File.WriteAllBytesAsync(
            pdfPath,
            [0x25, 0x50, 0x44, 0x46],
            CancellationToken.None);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            PythonExecutable = "/usr/bin/python3",
            PdfParserScriptPath = scriptPath,
            MaxPdfSizeBytes = 1024,
            PdfExtractionTimeoutSeconds = 5
        });

        var service = new PythonPdfExtractionService(options);

        // Act
        var result = await service.ExtractAsync(
            pdfPath,
            CancellationToken.None);

        // Assert
        result.DocumentType.Should().Be("bank_statement");

        using var jsonDocument = JsonDocument.Parse(result.JsonData);

        jsonDocument.RootElement
            .GetProperty("account")
            .GetString()
            .Should()
            .Be("synthetic");
    }

    [Fact]
    public async Task ExtractAsync_PythonExitsWithError_ThrowsInvalidOperationException()
    {
        // Arrange
        var scriptPath = Path.Combine(_testDirectory, "parser-error.py");

        await File.WriteAllTextAsync(
            scriptPath,
            """
            import sys

            print("Parser failed", file=sys.stderr)
            sys.exit(1)
            """,
            CancellationToken.None);

        var pdfPath = Path.Combine(_inputDirectory, "statement.pdf");

        await File.WriteAllBytesAsync(
            pdfPath,
            [0x25, 0x50, 0x44, 0x46],
            CancellationToken.None);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            PythonExecutable = "/usr/bin/python3",
            PdfParserScriptPath = scriptPath,
            MaxPdfSizeBytes = 1024,
            PdfExtractionTimeoutSeconds = 5
        });

        var service = new PythonPdfExtractionService(options);

        // Act
        var act = () => service.ExtractAsync(
            pdfPath,
            CancellationToken.None);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("PDF extraction failed. Check the parser diagnostics.");
    }

    [Fact]
    public async Task ExtractAsync_PythonReturnsInvalidJson_ThrowsJsonException()
    {
        // Arrange
        var scriptPath = Path.Combine(_testDirectory, "parser-invalid-json.py");

        await File.WriteAllTextAsync(
            scriptPath,
            """
        print("This is not valid JSON")
        """,
            CancellationToken.None);

        var pdfPath = Path.Combine(_inputDirectory, "statement.pdf");

        await File.WriteAllBytesAsync(
            pdfPath,
            [0x25, 0x50, 0x44, 0x46],
            CancellationToken.None);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            PythonExecutable = "/usr/bin/python3",
            PdfParserScriptPath = scriptPath,
            MaxPdfSizeBytes = 1024,
            PdfExtractionTimeoutSeconds = 5
        });

        var service = new PythonPdfExtractionService(options);

        // Act
        var act = () => service.ExtractAsync(
            pdfPath,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<JsonException>();
    }

    [Fact]
    public async Task ExtractAsync_PythonExecutionExceedsTimeout_ThrowsTimeoutException()
    {
        // Arrange
        var scriptPath = Path.Combine(_testDirectory, "parser-timeout.py");

        await File.WriteAllTextAsync(
            scriptPath,
            """
        import time
        time.sleep(10)
        """,
            CancellationToken.None);

        var pdfPath = Path.Combine(_inputDirectory, "statement.pdf");

        await File.WriteAllBytesAsync(
            pdfPath,
            [0x25, 0x50, 0x44, 0x46],
            CancellationToken.None);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            PythonExecutable = "/usr/bin/python3",
            PdfParserScriptPath = scriptPath,
            MaxPdfSizeBytes = 1024,
            PdfExtractionTimeoutSeconds = 1
        });

        var service = new PythonPdfExtractionService(options);

        // Act
        var act = () => service.ExtractAsync(
            pdfPath,
            CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<TimeoutException>()
            .WithMessage("*configured timeout of 1 seconds*");
    }

    [Fact]
    public async Task ExtractAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var scriptPath = Path.Combine(_testDirectory, "parser-cancellation.py");

        await File.WriteAllTextAsync(
            scriptPath,
            """
        import time
        time.sleep(30)
        """,
            CancellationToken.None);

        var pdfPath = Path.Combine(_inputDirectory, "statement.pdf");

        await File.WriteAllBytesAsync(
            pdfPath,
            [0x25, 0x50, 0x44, 0x46],
            CancellationToken.None);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory,
            PythonExecutable = "/usr/bin/python3",
            PdfParserScriptPath = scriptPath,
            MaxPdfSizeBytes = 1024,
            PdfExtractionTimeoutSeconds = 30
        });

        var service = new PythonPdfExtractionService(options);

        using var cancellationTokenSource = new CancellationTokenSource();

        // Act
        var extractionTask = service.ExtractAsync(
            pdfPath,
            cancellationTokenSource.Token);

        await Task.Delay(500, CancellationToken.None);
        await cancellationTokenSource.CancelAsync();

        // Assert
        Func<Task> act = async () => await extractionTask;

        await act.Should()
            .ThrowAsync<OperationCanceledException>();
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, recursive: true);
        }
    }
}