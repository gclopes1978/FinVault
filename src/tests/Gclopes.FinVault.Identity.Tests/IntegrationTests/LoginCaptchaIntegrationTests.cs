using FluentAssertions;
using Gclopes.FinVault.Identity.Services.Interfaces;
using Gclopes.FinVault.Identity.Tests.IntegrationTests.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.IntegrationTests;

public class LoginCaptchaIntegrationTests(IntegrationTestFixture factory) : IClassFixture<IntegrationTestFixture>
{
    private const string LoginUrl = "/api/v1/auth/login";
    private const string ValidToken = "valid-token";

    private sealed class FakeTurnstileVerifier : ITurnstileVerifier
    {
        public bool IsEnabled => true;

        public Task<bool> VerifyAsync(string? token, string? ip, CancellationToken ct) =>
            Task.FromResult(token == ValidToken);
    }

    // New host per call: fresh in-memory DB and a fresh LoginAttemptStore singleton
    private WebApplicationFactory<Program> CreateCaptchaEnabledFactory() =>
        factory.WithWebHostBuilder(builder =>
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ITurnstileVerifier>();
                services.AddSingleton<ITurnstileVerifier>(new FakeTurnstileVerifier());
            }));

    private static async Task FailLoginAsync(HttpClient client, string email, int times, CancellationToken ct)
    {
        for (var i = 0; i < times; i++)
        {
            var response = await client.PostAsJsonAsync(LoginUrl, new { Email = email, Password = "wrongpassword" }, ct);
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }
    }

    [Fact]
    public async Task Login_ShouldNeverRequireCaptcha_WhenTurnstileIsDisabled()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = factory.CreateClient();

        await FailLoginAsync(client, $"nobody_{Guid.NewGuid()}@finvault.com", times: 6, ct);
    }

    [Fact]
    public async Task Login_ShouldReturn428_AfterRepeatedFailuresForTheSameEmail()
    {
        var ct = TestContext.Current.CancellationToken;
        using var custom = CreateCaptchaEnabledFactory();
        var client = custom.CreateClient();
        var email = $"nobody_{Guid.NewGuid()}@finvault.com";

        await FailLoginAsync(client, email, times: 3, ct);
        var blocked = await client.PostAsJsonAsync(LoginUrl, new { Email = email, Password = "wrongpassword" }, ct);

        blocked.StatusCode.Should().Be(HttpStatusCode.PreconditionRequired);
        (await blocked.Content.ReadAsStringAsync(ct)).Should().Contain("captcha_required");
    }

    [Fact]
    public async Task Login_ShouldReturn428_WhenCaptchaTokenIsInvalid()
    {
        var ct = TestContext.Current.CancellationToken;
        using var custom = CreateCaptchaEnabledFactory();
        var client = custom.CreateClient();
        var email = $"nobody_{Guid.NewGuid()}@finvault.com";
        await FailLoginAsync(client, email, times: 3, ct);

        var response = await client.PostAsJsonAsync(
            LoginUrl, new { Email = email, Password = "wrongpassword", CaptchaToken = "bad-token" }, ct);

        response.StatusCode.Should().Be(HttpStatusCode.PreconditionRequired);
    }

    [Fact]
    public async Task Login_ShouldCheckPassword_WhenCaptchaTokenIsValid()
    {
        var ct = TestContext.Current.CancellationToken;
        using var custom = CreateCaptchaEnabledFactory();
        var client = custom.CreateClient();
        var email = $"nobody_{Guid.NewGuid()}@finvault.com";
        await FailLoginAsync(client, email, times: 3, ct);

        var response = await client.PostAsJsonAsync(
            LoginUrl, new { Email = email, Password = "wrongpassword", CaptchaToken = ValidToken }, ct);

        // Reaches the password check (401), instead of being stopped by the CAPTCHA gate (428)
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_ShouldSucceedWithValidCaptchaAndResetTheCounter()
    {
        var ct = TestContext.Current.CancellationToken;
        using var custom = CreateCaptchaEnabledFactory();
        var client = custom.CreateClient();
        var email = $"user_{Guid.NewGuid()}@finvault.com";

        using (var scope = custom.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            await userManager.CreateAsync(new IdentityUser { UserName = email, Email = email }, "Password123!");
        }

        await FailLoginAsync(client, email, times: 3, ct);

        var withCaptcha = await client.PostAsJsonAsync(
            LoginUrl, new { Email = email, Password = "Password123!", CaptchaToken = ValidToken }, ct);
        withCaptcha.StatusCode.Should().Be(HttpStatusCode.OK);

        // Success resets the per-email counter, so no CAPTCHA is needed anymore
        var withoutCaptcha = await client.PostAsJsonAsync(
            LoginUrl, new { Email = email, Password = "Password123!" }, ct);
        withoutCaptcha.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}