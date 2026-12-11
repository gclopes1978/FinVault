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

    [Theory]
    [InlineData("password12345")] // Sem maiúscula nem carácter especial
    [InlineData("PASSWORD12345!")] // Sem minúscula
    [InlineData("Password!!!!!")] // Sem número
    [InlineData("Password12345")] // Sem carácter especial
    public void Validate_ShouldFail_WhenPasswordDoesNotMeetComplexityRequirements(
    string password)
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
    public void Validate_ShouldFail_WhenPasswordAndConfirmationDoNotMatch()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            "P@ssword123!",
            "P@ssword456!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.ConfirmPassword));
    }

    [Fact]
    public void Validate_ShouldFail_WhenPasswordIsEmpty()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            string.Empty,
            string.Empty);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.Password));
    }

    [Fact]
    public void Validate_ShouldFail_WhenConfirmationIsEmpty()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "Ana Silva",
            "test@finvault.com",
            "P@ssword123!",
            string.Empty);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.ConfirmPassword));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameIsEmpty()
    {
        var command = new RegisterUserCommand(
            string.Empty,
            "test@finvault.com",
            "P@ssword123!",
            "P@ssword123!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.FullName));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameHasLessThanTwoCharacters()
    {
        var command = new RegisterUserCommand(
            "A",
            "test@finvault.com",
            "P@ssword123!",
            "P@ssword123!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.FullName));
    }

    [Fact]
    public void Validate_ShouldFail_WhenFullNameExceeds100Characters()
    {
        var command = new RegisterUserCommand(
            new string('A', 101),
            "test@finvault.com",
            "P@ssword123!",
            "P@ssword123!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.FullName));
    }

    [Fact]
    public void Validate_ShouldFail_WhenEmailIsEmpty()
    {
        var command = new RegisterUserCommand(
            "Ana Silva",
            string.Empty,
            "P@ssword123!",
            "P@ssword123!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.Email));
    }

    [Theory]
    [InlineData("invalid-email")]
    [InlineData("test@")]
    [InlineData("@finvault.com")]
    public void Validate_ShouldFail_WhenEmailIsInvalid(string email)
    {
        var command = new RegisterUserCommand(
            "Ana Silva",
            email,
            "P@ssword123!",
            "P@ssword123!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(error =>
            error.PropertyName == nameof(RegisterUserCommand.Email));
    }
}