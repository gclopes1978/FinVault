using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Infrastructure.Discovery;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Microsoft.Extensions.Options;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests;

public sealed class InputDocumentDiscoveryServiceTests : IDisposable
{
    private readonly string _inputDirectory;
    private readonly InputDocumentDiscoveryService _service;

    public InputDocumentDiscoveryServiceTests()
    {
        _inputDirectory = Path.Combine(
            Path.GetTempPath(),
            $"FinVaultTests_{Guid.NewGuid():N}");

        Directory.CreateDirectory(_inputDirectory);

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = _inputDirectory
        });

        _service = new InputDocumentDiscoveryService(options);
    }

    [Theory]
    [InlineData("current-account", "account.pdf", InputDocumentType.CurrentAccount)]
    [InlineData("pension-fund", "fund.pdf", InputDocumentType.PensionFund)]
    [InlineData("Fundo PPR", "fund.pdf", InputDocumentType.PensionFund)]
    [InlineData("pension-insurance", "insurance.pdf", InputDocumentType.PensionInsurance)]
    [InlineData("Seguro PPR", "insurance.pdf", InputDocumentType.PensionInsurance)]
    [InlineData("trading212", "trading.pdf", InputDocumentType.Trading212)]
    [InlineData("xtb", "statement.xlsx", InputDocumentType.Xtb)]
    public async Task DiscoverAsync_ShouldDiscoverDocument_WhenFileExists(
        string category,
        string fileName,
        InputDocumentType expectedType)
    {
        // Arrange
        var categoryDirectory = Path.Combine(_inputDirectory, category);
        Directory.CreateDirectory(categoryDirectory);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var filePath = Path.Combine(categoryDirectory, fileName);

        await File.WriteAllTextAsync(
            filePath,
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().ContainSingle();

        documents[0].FileName.Should().Be(fileName);
        documents[0].DocumentType.Should().Be(expectedType);
        documents[0].FilePath.Should().Be(Path.GetFullPath(filePath));
    }

    [Fact]
    public async Task DiscoverAsync_ShouldIgnoreUnsupportedExtensions()
    {
        // Arrange
        var categoryDirectory = Path.Combine(
            _inputDirectory,
            "current-account");

        Directory.CreateDirectory(categoryDirectory);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        await File.WriteAllTextAsync(
            Path.Combine(categoryDirectory, "statement.xlsx"),
            "test",
            cancellationToken);

        await File.WriteAllTextAsync(
            Path.Combine(categoryDirectory, "statement.csv"),
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().BeEmpty();
    }

    [Fact]
    public async Task DiscoverAsync_ShouldIgnoreMissingCategoryDirectories()
    {
        // Arrange
        Directory.CreateDirectory(
            Path.Combine(_inputDirectory, "current-account"));

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        await File.WriteAllTextAsync(
            Path.Combine(_inputDirectory, "current-account", "account.pdf"),
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().ContainSingle();
        documents[0].DocumentType.Should().Be(InputDocumentType.CurrentAccount);
    }

    [Fact]
    public async Task DiscoverAsync_ShouldNotSearchSubdirectories()
    {
        // Arrange
        var nestedDirectory = Path.Combine(
            _inputDirectory,
            "current-account",
            "archive");

        Directory.CreateDirectory(nestedDirectory);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        await File.WriteAllTextAsync(
            Path.Combine(nestedDirectory, "account.pdf"),
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().BeEmpty();
    }

    [Fact]
    public async Task DiscoverAsync_ShouldThrow_WhenInputDirectoryDoesNotExist()
    {
        // Arrange
        var missingDirectory = Path.Combine(
            Path.GetTempPath(),
            $"FinVaultMissing_{Guid.NewGuid():N}");

        var options = Options.Create(new SyntheticPortfolioOptions
        {
            InputDirectory = missingDirectory
        });

        var service = new InputDocumentDiscoveryService(options);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        // Act
        var act = () => service.DiscoverAsync(cancellationToken);

        // Assert
        await act.Should().ThrowAsync<DirectoryNotFoundException>();
    }

    [Fact]
    public async Task DiscoverAsync_ShouldThrow_WhenCancellationIsRequested()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        var act = () => _service.DiscoverAsync(
            cancellationTokenSource.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Theory]
    [InlineData("account.PDF")]
    [InlineData("account.Pdf")]
    [InlineData("account.pdf")]
    public async Task DiscoverAsync_ShouldAcceptPdfExtensionsRegardlessOfCase(
    string fileName)
    {
        // Arrange
        var categoryDirectory = Path.Combine(
            _inputDirectory,
            "current-account");

        Directory.CreateDirectory(categoryDirectory);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        await File.WriteAllTextAsync(
            Path.Combine(categoryDirectory, fileName),
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().ContainSingle();
        documents[0].FileName.Should().Be(fileName);
    }

    [Theory]
    [InlineData("statement.XLSX")]
    [InlineData("statement.Xlsx")]
    [InlineData("statement.xlsx")]
    public async Task DiscoverAsync_ShouldAcceptExcelExtensionsRegardlessOfCase(
        string fileName)
    {
        // Arrange
        var categoryDirectory = Path.Combine(
            _inputDirectory,
            "xtb");

        Directory.CreateDirectory(categoryDirectory);

        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        await File.WriteAllTextAsync(
            Path.Combine(categoryDirectory, fileName),
            "test",
            cancellationToken);

        // Act
        var documents = await _service.DiscoverAsync(cancellationToken);

        // Assert
        documents.Should().ContainSingle();
        documents[0].FileName.Should().Be(fileName);
    }

    public void Dispose()
    {
        if (Directory.Exists(_inputDirectory))
        {
            Directory.Delete(_inputDirectory, recursive: true);
        }
    }
}