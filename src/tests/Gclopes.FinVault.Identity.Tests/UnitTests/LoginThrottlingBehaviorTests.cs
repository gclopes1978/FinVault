using Gclopes.FinVault.Identity.Application.Behaviors;
using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.DTOs;
using Gclopes.FinVault.Identity.Application.Exceptions;
using Gclopes.FinVault.Identity.Services.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public sealed class LoginThrottlingBehaviorTests
{
    private readonly Mock<ILoginAttemptStore> _store = new();
    private readonly Mock<ITurnstileVerifier> _turnstile = new();
    private readonly DefaultHttpContext _httpContext = new();

    private readonly IConfiguration _configuration;

    private const string Email = "test@example.com";

    public LoginThrottlingBehaviorTests()
    {
        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Login:GlobalFailuresPerMinuteForCaptcha"] = "100",
                ["Login:EmailFailuresForCaptcha"] = "3",
                ["Login:MinFailureDelayMs"] = "0"
            })
            .Build();
    }

    private LoginThrottlingBehavior CreateBehavior()
    {
        var httpContextAccessor = new HttpContextAccessor
        {
            HttpContext = _httpContext
        };

        return new LoginThrottlingBehavior(
            _store.Object,
            _turnstile.Object,
            httpContextAccessor,
            _configuration);
    }

    private static LoginUserCommand CreateCommand(string? captchaToken = null)
    {
        return new LoginUserCommand(
            Email,
            "Password123!",
            captchaToken);
    }

    [Fact]
    public async Task Handle_WhenCaptchaIsDisabled_ShouldCallNext()
    {
        // Arrange
        _turnstile.SetupGet(x => x.IsEnabled).Returns(false);

        static Task<AuthenticationResponse?> Next(CancellationToken _) =>
            Task.FromResult<AuthenticationResponse?>(null);

        RequestHandlerDelegate<AuthenticationResponse?> next = Next;

        var behavior = CreateBehavior();

        // Act
        var result = await behavior.Handle(
            CreateCommand(),
            next,
            CancellationToken.None);

        // Assert
        Assert.Null(result);

        _turnstile.Verify(
            x => x.VerifyAsync(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        _store.Verify(
            x => x.RegisterFailure(Email),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenCaptchaIsRequiredAndTokenIsMissing_ShouldThrowCaptchaRequiredException()
    {
        // Arrange
        _turnstile.SetupGet(x => x.IsEnabled).Returns(true);

        _store.Setup(x => x.GetFailures(Email)).Returns(3);

        _turnstile
            .Setup(x => x.VerifyAsync(
                null,
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var nextCalled = false;

        Task<AuthenticationResponse?> Next(CancellationToken _)
        {
            nextCalled = true;
            return Task.FromResult<AuthenticationResponse?>(null);
        }

        RequestHandlerDelegate<AuthenticationResponse?> next = Next;

        var behavior = CreateBehavior();

        // Act & Assert
        await Assert.ThrowsAsync<CaptchaRequiredException>(() =>
            behavior.Handle(
                CreateCommand(),
                next,
                CancellationToken.None));

        Assert.False(nextCalled);

        _turnstile.Verify(
            x => x.VerifyAsync(
                null,
                It.IsAny<string?>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _store.Verify(
            x => x.RegisterFailure(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenLoginFails_ShouldRegisterFailure()
    {
        // Arrange
        _turnstile.SetupGet(x => x.IsEnabled).Returns(false);

        static Task<AuthenticationResponse?> Next(CancellationToken _) =>
            Task.FromResult<AuthenticationResponse?>(null);

        RequestHandlerDelegate<AuthenticationResponse?> next = Next;

        var behavior = CreateBehavior();

        // Act
        var result = await behavior.Handle(
            CreateCommand(),
            next,
            CancellationToken.None);

        // Assert
        Assert.Null(result);

        _store.Verify(
            x => x.RegisterFailure(Email),
            Times.Once);

        _store.Verify(
            x => x.Reset(Email),
            Times.Never);
    }

    [Fact]
    public async Task Handle_WhenLoginSucceeds_ShouldResetFailures()
    {
        // Arrange
        _turnstile.SetupGet(x => x.IsEnabled).Returns(false);

        var expectedResponse = new AuthenticationResponse(
            "test-jwt-token",
            DateTime.UtcNow.AddHours(1));

        Task<AuthenticationResponse?> Next(CancellationToken _) =>
            Task.FromResult<AuthenticationResponse?>(expectedResponse);

        RequestHandlerDelegate<AuthenticationResponse?> next = Next;

        var behavior = CreateBehavior();

        // Act
        var result = await behavior.Handle(
            CreateCommand(),
            next,
            CancellationToken.None);

        // Assert
        Assert.Same(expectedResponse, result);

        _store.Verify(
            x => x.Reset(Email),
            Times.Once);

        _store.Verify(
            x => x.RegisterFailure(It.IsAny<string>()),
            Times.Never);
    }
}