using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RemoteAccess.Common.Redis;
using RemoteAccess.Notification.Application.Email;
using RemoteAccess.Notification.Infrastructure.Email;
using RemoteAccess.Notification.Infrastructure.Redis;

namespace RemoteAccess.Notification.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var codes = configuration.GetSection("EmailCodes").Get<EmailCodeOptions>() ?? new();
        new EmailCodeOptionsValidator().ValidateAndThrow(codes);
        var smtp = configuration.GetSection("Smtp").Get<SmtpSettings>() ?? new();
        new SmtpSettingsValidator().ValidateAndThrow(smtp);

        services.AddSingleton(codes);
        services.AddSingleton(smtp);
        services.AddRedisClient(settings =>
        {
            settings.Configuration = configuration["Redis:Configuration"] ?? "localhost:6379";
            settings.InstanceName = configuration["Redis:InstanceName"] ?? "notification:";
        });
        services.AddSingleton<IEmailCodeStore, RedisEmailCodeStore>();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        return services;
    }
}
