namespace PragyaAI.Api.Extensions;

using PragyaAI.Api.Middleware;

public static class ApplicationBuilderExtensions
{
    public static IApplicationBuilder UsePragyaExceptionHandling(
        this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}