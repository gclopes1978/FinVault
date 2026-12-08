using FluentValidation.TestHelper;
using Gclopes.FinVault.Identity.Application.Commands;
using Gclopes.FinVault.Identity.Application.Validators;
using Xunit;

namespace Gclopes.FinVault.Identity.Tests.UnitTests;

public class LoginUserCommandValidatorTests
{
    private readonly LoginUserCommandValidator _validator = new();

    [Fact]
    public void Validate_ShouldPass_ForValidCommand()
    {
        var result = _validator.TestValidate(new LoginUserCommand("user@finvault.com", "Password123!"));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_ShouldFail_WhenEmailIsTooLong()
    {
        var email = new string('a', 251) + "@x.com";

        var result = _validator.TestValidate(new LoginUserCommand(email, "Password123!"));

        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Validate_ShouldAcceptPasswordOfMaximumLength()
    {
        var result = _validator.TestValidate(new LoginUserCommand("user@finvault.com", new string('p', 128)));

        result.ShouldNotHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_ShouldFail_WhenPasswordIsTooLong()
    {
        var result = _validator.TestValidate(new LoginUserCommand("user@finvault.com", new string('p', 129)));

        result.ShouldHaveValidationErrorFor(x => x.Password);
    }

    [Fact]
    public void Validate_ShouldAcceptCaptchaTokenOfMaximumLength()
    {
        var result = _validator.TestValidate(
            new LoginUserCommand("user@finvault.com", "Password123!", new string('t', 2048)));

        result.ShouldNotHaveValidationErrorFor(x => x.CaptchaToken);
    }

    [Fact]
    public void Validate_ShouldFail_WhenCaptchaTokenIsTooLong()
    {
        var result = _validator.TestValidate(
            new LoginUserCommand("user@finvault.com", "Password123!", new string('t', 2049)));

        result.ShouldHaveValidationErrorFor(x => x.CaptchaToken);
    }
}