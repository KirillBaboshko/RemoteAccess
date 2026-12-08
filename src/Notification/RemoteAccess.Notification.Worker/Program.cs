using MassTransit;
using RemoteAccess.Notification.Application;
using RemoteAccess.Notification.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RemoteAccess.Common.RabbitMq;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMassTransit(bus =>
{
    bus.AddConsumer<IssueEmailCodeConsumer>();
    bus.AddConsumer<VerifyEmailCodeConsumer>();
    bus.AddConsumer<DeliverEmailCodeConsumer>();
    bus.UsingRabbitMq((context, config) =>
    {
        config.ConfigureBroker(context);
        config.ReceiveEndpoint(EmailConfirmationQueues.Issue, endpoint =>
        {
            endpoint.UseInMemoryOutbox(context);
            endpoint.ConfigureConsumer<IssueEmailCodeConsumer>(context);
        });
        config.ReceiveEndpoint(EmailConfirmationQueues.Verify, endpoint => endpoint.ConfigureConsumer<VerifyEmailCodeConsumer>(context));
        config.ReceiveEndpoint(EmailConfirmationQueues.Deliver, endpoint =>
        {
            endpoint.UseMessageRetry(retry => retry.Intervals(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5),
                TimeSpan.FromSeconds(15), TimeSpan.FromMinutes(2)));
            endpoint.ConfigureConsumer<DeliverEmailCodeConsumer>(context);
        });
    });
});
await builder.Build().RunAsync();
