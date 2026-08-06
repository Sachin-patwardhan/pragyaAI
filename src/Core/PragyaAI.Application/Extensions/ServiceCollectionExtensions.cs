using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PragyaAI.Application.Behaviors;
using System.Reflection;
using MediatR;

namespace PragyaAI.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
    this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        });

        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);

        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);

        return services;
    }
}