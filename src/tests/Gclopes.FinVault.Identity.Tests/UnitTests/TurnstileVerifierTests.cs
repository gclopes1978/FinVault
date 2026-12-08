using FluentAssertions;
using Gclopes.FinVault.Identity.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using System.Net;
using System.Text;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public class TurnstileVerifierTests
{
    private sealed class StubHandler(Func<HttpRequestMessage, Task<HttpResponseMessage>> responder)
        : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public string? LastBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            LastBody = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return await responder(request);
        }
    }

    private static StubHandler Responds(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => Task.FromResult(new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        }));

    private static TurnstileVerifier CreateVerifier(StubHandler handler, string? secret = "test-secret")
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Turnstile:SecretKey"] = secret,
                ["Turnstile:SiteVerifyUrl"] = "https://turnstile.test/siteverify"
            })
            .Build();

        return new TurnstileVerifier(new HttpClient(handler), config, NullLogger<TurnstileVerifier>.Instance);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsEnabled_ShouldBeFalse_WhenSecretIsMissing(string? secret)
    {
        CreateVerifier(Responds("{}"), secret).IsEnabled.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyAsync_ShouldReturnFalseWithoutHttpCall_WhenDisabled()
    {
        var handler = Responds("""{"success":true}""");

        var result = await CreateVerifier(handler, secret: null)
            .VerifyAsync("token", "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
        handler.Calls.Should().Be(0);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task VerifyAsync_ShouldReturnFalseWithoutHttpCall_WhenTokenIsBlank(string token)
    {
        var handler = Responds("""{"success":true}""");

        var result = await CreateVerifier(handler)
            .VerifyAsync(token, "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
        handler.Calls.Should().Be(0);
    }

    [Fact]
    public async Task VerifyAsync_ShouldReturnFalseWithoutHttpCall_WhenTokenIsTooLong()
    {
        var handler = Responds("""{"success":true}""");

        var result = await CreateVerifier(handler)
            .VerifyAsync(new string('a', 2049), "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
        handler.Calls.Should().Be(0);
    }

    [Fact]
    public async Task VerifyAsync_ShouldReturnTrueAndSendExpectedForm_WhenCloudflareConfirms()
    {
        var handler = Responds("""{"success":true}""");

        var result = await CreateVerifier(handler)
            .VerifyAsync("good-token", "203.0.113.7", TestContext.Current.CancellationToken);

        result.Should().BeTrue();
        handler.LastBody.Should()
            .Contain("secret=test-secret")
            .And.Contain("response=good-token")
            .And.Contain("remoteip=203.0.113.7");
    }

    [Fact]
    public async Task VerifyAsync_ShouldOmitRemoteIp_WhenIpIsUnknown()
    {
        var handler = Responds("""{"success":true}""");

        await CreateVerifier(handler)
            .VerifyAsync("good-token", null, TestContext.Current.CancellationToken);

        handler.LastBody.Should().NotContain("remoteip");
    }

    [Fact]
    public async Task VerifyAsync_ShouldReturnFalse_WhenCloudflareRejectsTheToken()
    {
        var result = await CreateVerifier(Responds("""{"success":false}"""))
            .VerifyAsync("bad-token", "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyAsync_ShouldReturnFalse_WhenCloudflareReturnsServerError()
    {
        var result = await CreateVerifier(Responds("{}", HttpStatusCode.InternalServerError))
            .VerifyAsync("token", "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyAsync_ShouldFailClosed_WhenNetworkFails()
    {
        var handler = new StubHandler(_ => throw new HttpRequestException("boom"));

        var result = await CreateVerifier(handler)
            .VerifyAsync("token", "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task VerifyAsync_ShouldFailClosed_WhenRequestTimesOut()
    {
        var handler = new StubHandler(_ => throw new TaskCanceledException());

        var result = await CreateVerifier(handler)
            .VerifyAsync("token", "1.2.3.4", TestContext.Current.CancellationToken);

        result.Should().BeFalse();
    }
}