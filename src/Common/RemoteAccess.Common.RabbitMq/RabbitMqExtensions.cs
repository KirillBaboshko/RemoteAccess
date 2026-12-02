using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace RemoteAccess.Common.RabbitMq;

public static class RabbitMqExtensions
{
    public static void ConfigureBroker(this IRabbitMqBusFactoryConfigurator bus, IBusRegistrationContext context)
    {
        var config = context.GetRequiredService<IConfiguration>().GetSection("RabbitMq");
        bus.Host(config["Host"] ?? "localhost", config["VirtualHost"] ?? "/", host =>
        {
            host.Username(config["Username"] ?? "remoteaccess");
            host.Password(config["Password"] ?? throw new InvalidOperationException(ValidationErrorMessages.PasswordRequired));
        });
    }
}
