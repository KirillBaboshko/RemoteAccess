using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RemoteAccess.Common.RabbitMq;
using RemoteAccess.Common.Redis;
using RemoteAccess.Contracts.Notification;
using RemoteAccess.Notification.Application.Email;
using RemoteAccess.Notification.Infrastructure.Email;
using RemoteAccess.Notification.Infrastructure.Redis;
using RemoteAccess.Notification.Worker.Consumers;
using ValidationErrorMessages = RemoteAccess.Notification.Application.Email.ValidationErrorMessages;

var builder = Host.CreateApplicationBuilder(args);
var codes = builder.Configuration.GetSection("EmailCodes").Get<EmailCodeOptions>() ?? new();
if (string.IsNullOrWhiteSpace(codes.Secret) || codes.Secret.Length < 32 || codes.LifetimeSeconds < 1 ||
    codes.ResendSeconds < 1 || codes.ResendSeconds > codes.LifetimeSeconds || codes.MaxAttempts < 1)
    throw new InvalidOperationException(ValidationErrorMessages.SettingsInvalid);
builder.Services.AddSingleton(codes);
builder.Services.AddSingleton(builder.Configuration.GetSection("Smtp").Get<SmtpSettings>() ?? new());
builder.Services.AddRedisClient(settings =>
{
    settings.Configuration = builder.Configuration["Redis:Configuration"] ?? "localhost:6379";
    settings.InstanceName = builder.Configuration["Redis:InstanceName"] ?? "notification:";
});
builder.Services.AddSingleton<IEmailCodeStore, RedisEmailCodeStore>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddSingleton<EmailCodeService>();
builder.Services.AddMassTransit(bus =>
{
    bus.AddConsumer<IssueEmailCodeConsumer>();
    bus.AddConsumer<VerifyEmailCodeConsumer>();
    bus.AddConsumer<DeliverEmailCodeConsumer>();
    bus.UsingRabbitMq((context, config) =>
    {
        config.ConfigureBroker(context);
        config.ReceiveEndpoint(EmailConfirmationQueues.Issue, endpoint => endpoint.ConfigureConsumer<IssueEmailCodeConsumer>(context));
        config.ReceiveEndpoint(EmailConfirmationQueues.Verify, endpoint => endpoint.ConfigureConsumer<VerifyEmailCodeConsumer>(context));
        config.ReceiveEndpoint(EmailConfirmationQueues.Deliver, endpoint =>
        {
            endpoint.UseMessageRetry(retry => retry.Intervals(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15)));
            endpoint.ConfigureConsumer<DeliverEmailCodeConsumer>(context);
        });
    });
});
await builder.Build().RunAsync();
