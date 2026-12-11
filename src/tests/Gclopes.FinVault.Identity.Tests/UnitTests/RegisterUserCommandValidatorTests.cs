using FluentAssertions;
using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.Validators;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Theory]
    [InlineData("P@ss1234567")]
    [InlineData("P@ssword123")]
    public void Validate_ShouldFail_WhenPasswordHasLessThan12Characters(string password)
    {
        // Arrange
        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            password,
            password);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.Password));
    }

    [Fact]
    public void Validate_ShouldSucceed_WhenPasswordHasExactly12Characters()
    {
        // Arrange
        const string password = "P@ssword123!"; // 12 caracteres

        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            password,
            password);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ShouldSucceed_WhenPasswordHasMoreThan12Characters()
    {
        // Arrange
        const string password = "P@ssword123!45";

        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            password,
            password);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}