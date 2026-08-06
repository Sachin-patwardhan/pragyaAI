using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PragyaAI.Application.Common.Exceptions;

namespace PragyaAI.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Unhandled exception occurred.");

            await HandleExceptionAsync(
                context,
                exception);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        ProblemDetails problem;

        switch (exception)
        {
            case ValidationException validationException:

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                problem = new ValidationProblemDetails(
                    validationException.Errors
                        .GroupBy(e => e.PropertyName)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.ErrorMessage).ToArray()))
                {
                    Title = "Validation Failed",
                    Status = StatusCodes.Status400BadRequest
                };

                break;

            case NotFoundException:

                context.Response.StatusCode = StatusCodes.Status404NotFound;

                problem = new ProblemDetails
                {
                    Title = "Resource Not Found",
                    Status = StatusCodes.Status404NotFound,
                    Detail = exception.Message
                };

                break;

            case ConflictException:

                context.Response.StatusCode = StatusCodes.Status409Conflict;

                problem = new ProblemDetails
                {
                    Title = "Conflict",
                    Status = StatusCodes.Status409Conflict,
                    Detail = exception.Message
                };

                break;

            case UnauthorizedException:

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                problem = new ProblemDetails
                {
                    Title = "Unauthorized",
                    Status = StatusCodes.Status401Unauthorized,
                    Detail = exception.Message
                };

                break;

            case ForbiddenException:

                context.Response.StatusCode = StatusCodes.Status403Forbidden;

                problem = new ProblemDetails
                {
                    Title = "Forbidden",
                    Status = StatusCodes.Status403Forbidden,
                    Detail = exception.Message
                };

                break;

            case BusinessRuleException:

                context.Response.StatusCode = StatusCodes.Status400BadRequest;

                problem = new ProblemDetails
                {
                    Title = "Business Rule Violation",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = exception.Message
                };

                break;

            default:

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                problem = new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Status = StatusCodes.Status500InternalServerError,
                    Detail = "An unexpected error occurred."
                };

                break;
        }

        problem.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem);
    }
}