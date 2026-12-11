using System.Text.Json;
using FluentAssertions;
using Gclopes.FinVault.SyntheticPortfolio.Abstractions;
using Gclopes.FinVault.SyntheticPortfolio.Agent;
using Gclopes.FinVault.SyntheticPortfolio.Configuration;
using Gclopes.FinVault.SyntheticPortfolio.Models.Agent;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;

namespace Gclopes.FinVault.SyntheticPortfolio.Tests.UnitTests.Agent;

public sealed class AgentLoopTests
{
    private readonly Mock<IOllamaClient> _ollamaMock = new();
    private readonly Mock<IAgentTool> _toolMock = new();
    private readonly List<IReadOnlyList<OllamaChatMessage>> _conversationSnapshots = [];

    private AgentLoop CreateSut(int maxIterations, params OllamaChatMessage[] modelReplies)
    {
        _toolMock.SetupGet(tool => tool.Name).Returns("echo");
        _toolMock.SetupGet(tool => tool.Description).Returns("Echo tool.");
        _toolMock.SetupGet(tool => tool.ParametersSchema).Returns(AgentJson.EmptySchema);

        var replies = new Queue<OllamaChatMessage>(modelReplies);
        _ollamaMock
            .Setup(client => client.ChatAsync(
                It.IsAny<IReadOnlyList<OllamaChatMessage>>(),
                It.IsAny<IReadOnlyList<OllamaToolDefinition>>(),
                It.IsAny<CancellationToken>()))
            .Returns((IReadOnlyList<OllamaChatMessage> messages,
                IReadOnlyList<OllamaToolDefinition> _,
                CancellationToken _) =>
            {
                // Snapshot, because the loop keeps appending to the same list.
                _conversationSnapshots.Add([.. messages]);
                return Task.FromResult(replies.Dequeue());
            });

        return new AgentLoop(
            _ollamaMock.Object,
            new AgentToolRegistry([_toolMock.Object]),
            Options.Create(new SyntheticPortfolioOptions { AgentMaxIterations = maxIterations }),
            NullLogger<AgentLoop>.Instance);
    }

    private static OllamaChatMessage ToolCallReply(string toolName) => new()
    {
        Role = "assistant",
        ToolCalls =
        [
            new OllamaToolCall
            {
                Function = new OllamaToolCallFunction { Name = toolName }
            }
        ]
    };

    private static OllamaChatMessage FinalReply(string text) =>
        new() { Role = "assistant", Content = text };

    [Fact]
    public async Task RunAsync_ModelCallsToolThenAnswers_ReturnsFinalMessage()
    {
        // Arrange
        _toolMock
            .Setup(tool => tool.ExecuteAsync(It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("ok");
        var sut = CreateSut(5, ToolCallReply("echo"), FinalReply("done"));

        // Act
        var result = await sut.RunAsync("system", "user", CancellationToken.None);

        // Assert
        result.Completed.Should().BeTrue();
        result.Iterations.Should().Be(2);
        result.FinalMessage.Should().Be("done");
        _toolMock.Verify(
            tool => tool.ExecuteAsync(It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _conversationSnapshots[1][^1].Role.Should().Be("tool");
        _conversationSnapshots[1][^1].Content.Should().Be("ok");
    }

    [Fact]
    public async Task RunAsync_ModelCallsUnknownTool_SendsErrorBackToModel()
    {
        // Arrange
        var sut = CreateSut(5, ToolCallReply("missing"), FinalReply("done"));

        // Act
        var result = await sut.RunAsync("system", "user", CancellationToken.None);

        // Assert
        result.Completed.Should().BeTrue();
        _conversationSnapshots[1][^1].Content.Should().StartWith("ERROR: unknown tool 'missing'");
    }

    [Fact]
    public async Task RunAsync_ToolThrowsUnexpectedException_DoesNotLeakDetailsToModel()
    {
        // Arrange
        _toolMock
            .Setup(tool => tool.ExecuteAsync(It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("secret path /data/input/statement.pdf"));
        var sut = CreateSut(5, ToolCallReply("echo"), FinalReply("done"));

        // Act
        await sut.RunAsync("system", "user", CancellationToken.None);

        // Assert
        var toolMessage = _conversationSnapshots[1][^1];
        toolMessage.Content.Should().StartWith("ERROR:");
        toolMessage.Content.Should().NotContain("secret");
    }

    [Fact]
    public async Task RunAsync_ModelNeverStopsCallingTools_StopsAtMaxIterations()
    {
        // Arrange
        _toolMock
            .Setup(tool => tool.ExecuteAsync(It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("ok");
        var sut = CreateSut(
            3,
            ToolCallReply("echo"),
            ToolCallReply("echo"),
            ToolCallReply("echo"));

        // Act
        var result = await sut.RunAsync("system", "user", CancellationToken.None);

        // Assert
        result.Completed.Should().BeFalse();
        result.Iterations.Should().Be(3);
        _toolMock.Verify(
            tool => tool.ExecuteAsync(It.IsAny<JsonElement>(), It.IsAny<CancellationToken>()),
            Times.Exactly(3));
    }
}
