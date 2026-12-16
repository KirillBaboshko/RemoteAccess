using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MassTransit;
using RemoteAccess.Common.RabbitMq;
using RemoteAccess.Domain.Services.Email;
using RemoteAccess.Domain.Services.Devices;
using RemoteAccess.Domain.Services.Passwords;
using Microsoft.Extensions.DependencyInjection;
using RemoteAccess.Common.Data;
using RemoteAccess.Data.DataProviders.Users;
using RemoteAccess.Data.DataProviders.Devices;
using RemoteAccess.Domain.Repositories;
using RemoteAccess.Domain.Services.Token;
using RemoteAccess.Infrastructure.Database;
using RemoteAccess.Infrastructure.DataProviders;
using RemoteAccess.Infrastructure.Repositories;
using RemoteAccess.Infrastructure.Services;
using RemoteAccess.Infrastructure.Clients;
using RemoteAccess.Infrastructure.Settings;
using RemoteAccess.Contracts.Signaling.Devices;
using RemoteAccess.Contracts.Signaling.Sessions;
using RemoteAccess.Data.DataProviders.Sessions;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Redis;

namespace RemoteAccess.Infrastructure;

/// <summary>
/// Расширения для регистрации сервисов Infrastructure слоя
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddRedisClient(settings => configuration.GetSection("Redis").Bind(settings));
        services.AddOptions<DeviceSecurityOptions>().BindConfiguration("DeviceSecurity")
            .Validate(options => options.SearchesPerMinute > 0 && options.RegistrationsPerMinute > 0
                && options.AgentCredentialUpdatesPerMinute > 0,
                Common.Security.ValidationErrorMessages.RequestLimitsInvalid).ValidateOnStart();
        services.AddHttpContextAccessor();
        services.AddMassTransit(bus =>
        {
            bus.AddEntityFrameworkOutbox<AppDbContext>(options =>
            {
                options.QueryDelay = TimeSpan.FromSeconds(1);
                options.UsePostgres();
                options.UseBusOutbox();
            });
            bus.UsingRabbitMq((context, config) => config.ConfigureBroker(context));
        });
        services.AddScoped<IEmailConfirmationClient, EmailConfirmationClient>();
        services.AddScoped<IDeviceStatusPublisher, DeviceStatusPublisher>();
        services.AddScoped<IPasswordHashProvider, PasswordHashProvider>();
        services.AddOptions<SignalingApiSettings>().BindConfiguration("Signaling")
            .Validate(settings => settings.BaseUrl is { IsAbsoluteUri: true, Scheme: "http" or "https" }
                && settings.Timeout > TimeSpan.Zero,
                ValidationErrorMessages.SignalingSettingsInvalid).ValidateOnStart();
        services.AddGrpcClient<DeviceAvailability.DeviceAvailabilityClient>((provider, options) =>
            options.Address = provider.GetRequiredService<IOptions<SignalingApiSettings>>().Value.BaseUrl);
        services.AddScoped<IDeviceAvailabilityProvider, SignalingDeviceAvailabilityProvider>();
        services.AddGrpcClient<SessionHistory.SessionHistoryClient>((provider, options) =>
            options.Address = provider.GetRequiredService<IOptions<SignalingApiSettings>>().Value.BaseUrl);
        services.AddScoped<ISessionHistoryProvider, SignalingSessionHistoryProvider>();

        services.AddDbContext<AppDbContext>((provider, options) =>
        {
            var connection = provider.GetRequiredService<IConfiguration>().GetConnectionString("Database");
            if (string.IsNullOrWhiteSpace(connection))
                throw new InvalidOperationException(ValidationErrorMessages.DatabaseConnectionRequired);
            options.UseNpgsql(connection);
        });

        // Регистрация JWT
        services.AddOptions<JwtOptions>().BindConfiguration(JwtOptions.SectionName);
        services.AddSingleton<ITokenIssuer, JwtTokenIssuer>();

        // Регистрация UnitOfWork
        services.AddScoped<IUnitOfWork, Infrastructure.Data.UnitOfWork>();

        // Регистрация репозиториев (для записи - CQRS Write Side)
        services.AddScoped<IUsersRepository, UsersRepository>();
        services.AddScoped<IDevicesRepository, DevicesRepository>();

        // Регистрация DataProviders (для чтения - CQRS Read Side)
        services.AddScoped<IUserDataProvider, UsersDataProvider>();
        services.AddScoped<IDeviceDataProvider, DevicesDataProvider>();

        return services;
    }
}
