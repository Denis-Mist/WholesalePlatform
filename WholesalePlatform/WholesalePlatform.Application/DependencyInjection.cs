using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using FluentValidation;
using MediatR;
using WholesalePlatform.Application.Common.Behaviors;

namespace WholesalePlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Регистрация AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Регистрация MediatR
        services.AddMediatR(cfg => {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        // Регистрация всех валидаторов FluentValidation из этой сборки
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }
}