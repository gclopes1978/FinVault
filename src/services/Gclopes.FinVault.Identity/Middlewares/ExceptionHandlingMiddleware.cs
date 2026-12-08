using FluentValidation;
using Gclopes.FinVault.Identity.Application.Exceptions;
using System.Net;
using System.Text.Json;

namespace Gclopes.FinVault.Identity.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidationExceptionAsync(context, ex);
        }
        catch (CaptchaRequiredException)
        {
            // 428 is deliberate: distinct from 401 (bad credentials) and 429 (rate limited)
            await HandleCaptchaRequiredExceptionAsync(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unexpected error occurred.");
            await HandleGenericExceptionAsync(context);
        }
    }

    private static async Task HandleCaptchaRequiredExceptionAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status428PreconditionRequired;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync("""{"code":"captcha_required"}""", context.RequestAborted);
    }
    private static async Task HandleValidationExceptionAsync(HttpContext context, ValidationException exception)
    {
        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        context.Response.ContentType = "application/json";

        var errors = exception.Errors.Select(e => new { e.PropertyName, e.ErrorMessage });
        var result = JsonSerializer.Serialize(new { Errors = errors });

        await context.Response.WriteAsync(result, context.RequestAborted);
    }

    private static async Task HandleGenericExceptionAsync(HttpContext context)
    {
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
        await context.Response.WriteAsync("An error occurred processing your request.", context.RequestAborted);
    }
}