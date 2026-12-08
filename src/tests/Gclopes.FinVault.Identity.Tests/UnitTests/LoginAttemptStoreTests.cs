using FluentAssertions;
using Gclopes.FinVault.Identity.Services.Implementations;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public class LoginAttemptStoreTests
{
    private readonly LoginAttemptStore _store = new();

    [Fact]
    public void GetFailures_ShouldReturnZero_WhenNothingWasRegistered()
    {
        _store.GetFailures("a@b.com").Should().Be(0);
        _store.GetGlobalFailures().Should().Be(0);
    }

    [Fact]
    public void RegisterFailure_ShouldIncrementEmailAndGlobalCounters()
    {
        _store.RegisterFailure("a@b.com");
        _store.RegisterFailure("a@b.com");
        _store.RegisterFailure("c@d.com");

        _store.GetFailures("a@b.com").Should().Be(2);
        _store.GetFailures("c@d.com").Should().Be(1);
        _store.GetGlobalFailures().Should().Be(3);
    }

    [Theory]
    [InlineData("USER@Test.com")]
    [InlineData("  user@test.com  ")]
    public void RegisterFailure_ShouldNormalizeEmail(string variant)
    {
        _store.RegisterFailure("user@test.com");

        _store.GetFailures(variant).Should().Be(1);
    }

    [Fact]
    public void Reset_ShouldClearOnlyTheEmailCounter()
    {
        _store.RegisterFailure("a@b.com");
        _store.RegisterFailure("a@b.com");
        _store.RegisterFailure("c@d.com");

        _store.Reset("a@b.com");

        _store.GetFailures("a@b.com").Should().Be(0);
        _store.GetFailures("c@d.com").Should().Be(1);
        _store.GetGlobalFailures().Should().Be(3);
    }

    [Fact]
    public void RegisterFailure_ShouldNotLoseIncrements_UnderConcurrency()
    {
        Parallel.For(0, 1000, _ => _store.RegisterFailure("a@b.com"));

        _store.GetFailures("a@b.com").Should().Be(1000);
        _store.GetGlobalFailures().Should().Be(1000);
    }
}