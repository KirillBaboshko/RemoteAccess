using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using RemoteAccess.Common.Application.Behaviors;
using RemoteAccess.Notification.Application.Email;

namespace RemoteAccess.Notification.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        services.AddSingleton<EmailCodeGenerator>();
        return services;
    }
}
