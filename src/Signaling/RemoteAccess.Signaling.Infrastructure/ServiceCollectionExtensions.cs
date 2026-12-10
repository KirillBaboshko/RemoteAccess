using RemoteAccess.Common.EntityFrameworkCore.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Redis;
using RemoteAccess.Contracts.Core.Devices;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using RemoteAccess.Signaling.Clients.Devices;
using RemoteAccess.Signaling.Clients.Ice;
using RemoteAccess.Signaling.Clients.Signaling;
using RemoteAccess.Signaling.Data.DataProviders.Sessions;
using RemoteAccess.Signaling.Domain.Repositories;
using RemoteAccess.Signaling.Infrastructure.Clients;
using RemoteAccess.Signaling.Infrastructure.Database;
using RemoteAccess.Signaling.Infrastructure.DataProviders;
using RemoteAccess.Signaling.Infrastructure.Redis;
using RemoteAccess.Signaling.Infrastructure.Repositories;
using RemoteAccess.Signaling.Infrastructure.Services;
using RemoteAccess.Signaling.Infrastructure.Settings;
using StackExchange.Redis;
using MassTransit;
using RemoteAccess.Common.RabbitMq;
using RemoteAccess.Signaling.Domain.Exceptions;
using RemoteAccess.Signaling.Infrastructure.Consumers;
using FluentValidation;
using RemoteAccess.Signaling.Clients.Ice.Models;

namespace RemoteAccess.Signaling.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSignalingNotifier<THub>(this IServiceCollection services)
        where THub : Hub<ISignalingClient>
    {
        return services.AddSingleton<ISignalingNotifier, SignalingNotifier<THub>>();
    }

    public static IServiceCollection AddAndConfigureInfrastructure(this IServiceCollection services, InfrastructureSettings settings)
    {
        settings.Validate();
        return services.AddAndConfigureRedis(settings.RedisSettings)
            .AddAndConfigureDatabase(settings.ConnectionString)
            .AddAndConfigureGrpcClients(settings.CoreSettings)
            .AddAndConfigureIce(settings.IceSettings)
            .AddAndConfigureMessaging()
            .AddRepositories()
            .AddServices(settings.SessionSettings);
    }

    private static IServiceCollection AddAndConfigureRedis(this IServiceCollection services, RedisClientSettings settings)
    {
        services.AddRedisClient(options =>
        {
            options.Configuration = settings.Configuration;
            options.InstanceName = settings.InstanceName;
        });
        services.AddSignalR().AddStackExchangeRedis();
        services.AddOptions<Microsoft.AspNetCore.SignalR.StackExchangeRedis.RedisOptions>()
            .Configure<IConnectionMultiplexer, IOptions<RedisClientSettings>>((options, redis, clientSettings) =>
            {
                options.ConnectionFactory = _ => Task.FromResult(redis);
                options.Configuration.ChannelPrefix = RedisChannel.Literal(clientSettings.Value.InstanceName + SignalingRedisKeys.Backplane);
            });
        return services;
    }

    private static IServiceCollection AddAndConfigureDatabase(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SignalingDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IUnitOfWork>(provider => new UnitOfWork(provider.GetRequiredService<SignalingDbContext>()));
        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<ISessionHistoryRepository, SessionHistoryRepository>();
        services.AddScoped<ISessionHistoryDataProvider, SessionHistoryDataProvider>();
        services.AddSingleton<ISignalingState, RedisSignalingState>();
        services.AddSingleton<RedisSessionStream>();
        return services;
    }

    private static IServiceCollection AddAndConfigureMessaging(this IServiceCollection services)
    {
        services.AddMassTransit(bus =>
        {
            bus.AddConsumer<DeviceStatusChangedConsumer>();
            bus.UsingRabbitMq((context, config) =>
            {
                config.ConfigureBroker(context);
                config.ReceiveEndpoint(DeviceStatusQueues.Changed, endpoint =>
                {
                    endpoint.UseMessageRetry(retry =>
                    {
                        retry.Handle<SignalingException>(error => error.Kind == Common.Errors.ErrorKind.Unavailable);
                        // Недоступность Redis не должна приводить к потере события в очереди ошибок.
                        retry.Exponential(int.MaxValue, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(30),
                            TimeSpan.FromSeconds(5));
                    });
                    endpoint.ConfigureConsumer<DeviceStatusChangedConsumer>(context);
                });
            });
        });
        return services;
    }

    private static IServiceCollection AddAndConfigureGrpcClients(this IServiceCollection services, CoreApiSettings settings)
    {
        services.AddSingleton<IOptions<CoreApiSettings>>(Options.Create(settings));
        services.AddScoped<IDeviceAccessProvider, CoreDeviceAccessProvider>();
        services.AddGrpcClient<DeviceAccess.DeviceAccessClient>(options => options.Address = settings.BaseUrl);
        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services, SessionOptions sessionSettings)
    {
        services.AddSingleton<IOptions<SessionOptions>>(Options.Create(sessionSettings));
        services.AddSingleton<LocalConnections>();
        services.AddHostedService<SessionExpiryService>();
        services.AddHostedService<SessionHistoryService>();
        services.AddHostedService<SessionHistoryCleanupService>();
        services.AddHostedService<SessionNotificationService>();
        services.AddHostedService<DeviceAvailabilityService>();
        return services;
    }

    private static IServiceCollection AddAndConfigureIce(this IServiceCollection services, IceSettings settings)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IOptions<IceSettings>>(Options.Create(settings));
        services.AddSingleton<IValidator<IceConfigurationModel>, CloudflareIceConfigurationValidator>();
        services.AddHttpClient(nameof(CloudflareIceConfigurationProvider), client =>
        {
            client.BaseAddress = new Uri("https://rtc.live.cloudflare.com/v1/turn/keys/");
            client.DefaultRequestHeaders.UserAgent.ParseAdd("RemoteAccess-Signaling/1.0");
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
            client.Timeout = settings.Timeout;
            client.MaxResponseContentBufferSize = 64 * 1024;
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddSingleton<IIceConfigurationProvider, CloudflareIceConfigurationProvider>();
        return services;
    }
}
