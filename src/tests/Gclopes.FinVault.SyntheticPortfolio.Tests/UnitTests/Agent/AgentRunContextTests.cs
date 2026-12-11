using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Agent;
using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Agent;

public sealed class AgentRunContextTests
{
    private static InputDocument Document(string path, InputDocumentType type) =>
        new(path, Path.GetFileName(path), type);

    [Fact]
    public void Register_SameFileTwice_KeepsSingleOpaqueId()
    {
        // Arrange
        var sut = new AgentRunContext();
        var document = Document("/data/input/a.pdf", InputDocumentType.CurrentAccount);

        // Act
        sut.Register([document]);
        sut.Register([document]);

        // Assert
        sut.DocumentCount.Should().Be(1);
        sut.GetStatuses().Should().ContainSingle()
            .Which.Id.Should().Be("doc-1");
    }

    [Fact]
    public void GetStatuses_NeverExposesFileNameOrPath()
    {
        // Arrange
        var sut = new AgentRunContext();
        sut.Register([Document("/data/input/joao-silva.pdf", InputDocumentType.CurrentAccount)]);

        // Act
        var json = AgentJson.Serialize(sut.GetStatuses());

        // Assert
        json.Should().NotContain("joao");
        json.Should().NotContain("/data/input");
    }

    [Fact]
    public void GetDocument_UnknownId_ThrowsToolExecutionException()
    {
        // Arrange
        var sut = new AgentRunContext();

        // Act
        var act = () => sut.GetDocument("doc-99");

        // Assert
        act.Should().Throw<ToolExecutionException>();
    }

    [Fact]
    public void MarkSeeded_RemovesDocumentFromPendingAndCountsRecordsOnce()
    {
        // Arrange
        var sut = new AgentRunContext();
        sut.Register([Document("/data/input/a.pdf", InputDocumentType.CurrentAccount)]);

        // Act
        sut.MarkSeeded("doc-1", 10);
        sut.MarkSeeded("doc-1", 10);

        // Assert
        sut.PendingDocumentIds.Should().BeEmpty();
        sut.HandledRecordCount.Should().Be(10);
    }
}
