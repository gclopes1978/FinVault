using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Models;
using Gclopes.FinVault.SyntheticPortfolio.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Services;

public sealed class SyntheticPortfolioOrchestratorServiceTests
{
    private readonly Mock<IInputDocumentDiscoveryService> _documentDiscoveryMock = new();
    private readonly Mock<IPdfExtractionService> _pdfExtractionMock = new();
    private readonly Mock<IDemoPortfolioSeedService> _seedServiceMock = new();
    private readonly Mock<ILogger<SyntheticPortfolioOrchestratorService>> _loggerMock = new();

    private SyntheticPortfolioOrchestratorService CreateSut()
    {
        _seedServiceMock
            .Setup(service => service.SeedPdfAsync(
                It.IsAny<InputDocument>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);
        _seedServiceMock
            .Setup(service => service.SeedXtbAsync(
                It.IsAny<InputDocument>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(0);

        return new SyntheticPortfolioOrchestratorService(
            _documentDiscoveryMock.Object,
            _pdfExtractionMock.Object,
            _seedServiceMock.Object,
            _loggerMock.Object);
    }

    [Theory]
    [InlineData(InputDocumentType.CurrentAccount, "bank_statement")]
    [InlineData(InputDocumentType.PensionFund, "pension_fund")]
    [InlineData(InputDocumentType.PensionInsurance, "pension_insurance")]
    [InlineData(InputDocumentType.Trading212, "trading212_statement")]
    public async Task ExecuteAsync_DocumentTypeMatchesExpectedType_CompletesSuccessfully(
        InputDocumentType inputDocumentType,
        string extractedDocumentType)
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/document.pdf",
            "document.pdf",
            inputDocumentType);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        _pdfExtractionMock
            .Setup(service => service.ExtractAsync(
                document.FilePath,
                cancellationToken))
            .ReturnsAsync(new PdfExtractionResult(
                extractedDocumentType,
                """{"status":"synthetic"}"""));

        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should().NotThrowAsync();

        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                document.FilePath,
                cancellationToken),
            Times.Once);

        _seedServiceMock.Verify(
            service => service.SeedPdfAsync(
                document,
                "{\"status\":\"synthetic\"}",
                cancellationToken),
            Times.Once);
    }

    [Theory]
    [InlineData(InputDocumentType.CurrentAccount, "pension_fund")]
    [InlineData(InputDocumentType.PensionFund, "bank_statement")]
    [InlineData(InputDocumentType.PensionInsurance, "trading212_statement")]
    [InlineData(InputDocumentType.Trading212, "unknown")]
    public async Task ExecuteAsync_DocumentTypeDoesNotMatchExpectedType_ThrowsInvalidOperationException(
        InputDocumentType inputDocumentType,
        string extractedDocumentType)
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/document.pdf",
            "document.pdf",
            inputDocumentType);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        _pdfExtractionMock
            .Setup(service => service.ExtractAsync(
                document.FilePath,
                cancellationToken))
            .ReturnsAsync(new PdfExtractionResult(
                extractedDocumentType,
                """{"status":"synthetic"}"""));

        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("PDF document type mismatch*");
    }

    [Fact]
    public async Task ExecuteAsync_FirstDocumentHasMismatchedType_DoesNotExtractSubsequentDocuments()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var firstDocument = new InputDocument(
            "/input/first.pdf",
            "first.pdf",
            InputDocumentType.CurrentAccount);

        var secondDocument = new InputDocument(
            "/input/second.pdf",
            "second.pdf",
            InputDocumentType.Trading212);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([firstDocument, secondDocument]);

        _pdfExtractionMock
            .Setup(service => service.ExtractAsync(
                firstDocument.FilePath,
                cancellationToken))
            .ReturnsAsync(new PdfExtractionResult(
                "pension_fund",
                """{"status":"synthetic"}"""));

        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>();

        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                firstDocument.FilePath,
                cancellationToken),
            Times.Once);

        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                secondDocument.FilePath,
                cancellationToken),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_XtbDocumentDiscovered_ExtractsXtbDocument()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/statement.xlsx",
            "statement.xlsx",
            InputDocumentType.Xtb);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should().NotThrowAsync();

        _seedServiceMock.Verify(
            service => service.SeedXtbAsync(
                document,
                cancellationToken),
            Times.Once);

        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_NoDocumentsDiscovered_DoesNotExtractDocuments()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([]);

        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(cancellationToken);

        // Assert
        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        var cancellationToken = cancellationTokenSource.Token;
        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task ExecuteAsync_PdfExtractionFails_PropagatesException()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/document.pdf",
            "document.pdf",
            InputDocumentType.CurrentAccount);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        _pdfExtractionMock
            .Setup(service => service.ExtractAsync(
                document.FilePath,
                cancellationToken))
            .ThrowsAsync(new InvalidOperationException("Extraction failed."));

        var sut = CreateSut();

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Extraction failed.");
    }

    [Fact]
    public async Task ExecuteAsync_CancellationTokenProvided_PassesTokenToDependencies()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/document.pdf",
            "document.pdf",
            InputDocumentType.CurrentAccount);

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        _pdfExtractionMock
            .Setup(service => service.ExtractAsync(
                document.FilePath,
                cancellationToken))
            .ReturnsAsync(new PdfExtractionResult(
                "bank_statement",
                """{"status":"synthetic"}"""));

        var sut = CreateSut();

        // Act
        await sut.ExecuteAsync(cancellationToken);

        // Assert
        _documentDiscoveryMock.Verify(
            service => service.DiscoverAsync(cancellationToken),
            Times.Once);

        _pdfExtractionMock.Verify(
            service => service.ExtractAsync(
                document.FilePath,
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_XtbExtractionFails_PropagatesException()
    {
        // Arrange
        using var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        var document = new InputDocument(
            "/input/statement.xlsx",
            "statement.xlsx",
            InputDocumentType.Xtb);

        var sut = CreateSut();

        _documentDiscoveryMock
            .Setup(service => service.DiscoverAsync(cancellationToken))
            .ReturnsAsync([document]);

        _seedServiceMock
            .Setup(service => service.SeedXtbAsync(
                document,
                cancellationToken))
            .ThrowsAsync(new InvalidDataException("Invalid XTB workbook."));

        // Act
        var act = () => sut.ExecuteAsync(cancellationToken);

        // Assert
        await act.Should()
            .ThrowAsync<InvalidDataException>()
            .WithMessage("Invalid XTB workbook.");
    }
}