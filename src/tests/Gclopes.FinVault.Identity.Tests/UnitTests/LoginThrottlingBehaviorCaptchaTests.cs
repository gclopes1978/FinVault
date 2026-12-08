using FluentAssertions;
using Gclopes.FinVault.Identity.Application.Behaviors;
using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.DTOs;
using Gclopes.FinVault.Identity.Application.Exceptions;
using Gclopes.FinVault.Identity.Services.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Diagnostics;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public class LoginThrottlingBehaviorCaptchaTests
{
    private const string Email = "user@test.com";

    private static readonly AuthenticationResponse Success = new("token", DateTime.UtcNow.AddHours(1));

    private readonly Mock<ILoginAttemptStore> _store = new();
    private readonly Mock<ITurnstileVerifier> _turnstile = new();
    private int _nextCalls;

    private LoginThrottlingBehavior CreateBehavior(int minFailureDelayMs = 0)
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Login:GlobalFailuresPerMinuteForCaptcha"] = "100",
                ["Login:EmailFailuresForCaptcha"] = "3",
                ["Login:MinFailureDelayMs"] = minFailureDelayMs.ToString()
            })
            .Build();

        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };

        return new LoginThrottlingBehavior(_store.Object, _turnstile.Object, accessor, config);
    }

    private RequestHandlerDelegate<AuthenticationResponse?> Next(AuthenticationResponse? result) =>
        _ =>
        {
            _nextCalls++;
            return Task.FromResult(result);
        };

    [Fact]
    public async Task Handle_ShouldRequireCaptcha_WhenGlobalFailuresReachThreshold()
    {
        _turnstile.Setup(t => t.IsEnabled).Returns(true);
        _store.Setup(s => s.GetGlobalFailures()).Returns(100);

        var act = () => CreateBehavior().Handle(
            new LoginUserCommand(Email, "pwd"), Next(Success), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<CaptchaRequiredException>();
        _nextCalls.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldRequireCaptcha_WhenEmailFailuresReachThreshold()
    {
        _turnstile.Setup(t => t.IsEnabled).Returns(true);
        _store.Setup(s => s.GetFailures(Email)).Returns(3);

        var act = () => CreateBehavior().Handle(
            new LoginUserCommand(Email, "pwd"), Next(Success), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<CaptchaRequiredException>();
        _nextCalls.Should().Be(0);
    }

    [Fact]
    public async Task Handle_ShouldNotRequireCaptcha_WhenBelowThresholds()
    {
        _turnstile.Setup(t => t.IsEnabled).Returns(true);
        _store.Setup(s => s.GetGlobalFailures()).Returns(99);
        _store.Setup(s => s.GetFailures(Email)).Returns(2);

        var result = await CreateBehavior().Handle(
            new LoginUserCommand(Email, "pwd"), Next(Success), TestContext.Current.CancellationToken);

        result.Should().BeSameAs(Success);
        _nextCalls.Should().Be(1);
        _turnstile.Verify(
            t => t.VerifyAsync(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldProceed_WhenCaptchaIsRequiredAndTokenIsValid()
    {
        _turnstile.Setup(t => t.IsEnabled).Returns(true);
        _store.Setup(s => s.GetFailures(Email)).Returns(5);
        _turnstile
            .Setup(t => t.VerifyAsync("good-token", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await CreateBehavior().Handle(
            new LoginUserCommand(Email, "pwd", "good-token"), Next(Success), TestContext.Current.CancellationToken);

        result.Should().BeSameAs(Success);
        _nextCalls.Should().Be(1);
        _store.Verify(s => s.Reset(Email), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldNotCountCaptchaFailureAsLoginFailure()
    {
        _turnstile.Setup(t => t.IsEnabled).Returns(true);
        _store.Setup(s => s.GetFailures(Email)).Returns(5);

        var act = () => CreateBehavior().Handle(
            new LoginUserCommand(Email, "pwd", "bad-token"), Next(Success), TestContext.Current.CancellationToken);

        await act.Should().ThrowAsync<CaptchaRequiredException>();
        _store.Verify(s => s.RegisterFailure(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldDelayFailedLogins_ToTheConfiguredMinimum()
    {
        var stopwatch = Stopwatch.StartNew();

        var result = await CreateBehavior(minFailureDelayMs: 300).Handle(
            new LoginUserCommand(Email, "pwd"), Next(null), TestContext.Current.CancellationToken);

        stopwatch.Stop();
        result.Should().BeNull();
        stopwatch.Elapsed.Should().BeGreaterThanOrEqualTo(TimeSpan.FromMilliseconds(250));
        _store.Verify(s => s.RegisterFailure(Email), Times.Once);
    }
}