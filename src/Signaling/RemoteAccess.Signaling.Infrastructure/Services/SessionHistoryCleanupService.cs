using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RemoteAccess.Common.Data;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using RemoteAccess.Signaling.Infrastructure.Database;
using RemoteAccess.Signaling.Infrastructure.Redis;

namespace RemoteAccess.Signaling.Infrastructure.Services;

public sealed class SessionHistoryCleanupService : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly RedisSessionStream _stream;
    private readonly SessionOptions _options;
    private readonly ILogger<SessionHistoryCleanupService> _logger;

    public SessionHistoryCleanupService(IServiceScopeFactory scopes, RedisSessionStream stream,
        IOptions<SessionOptions> options, ILogger<SessionHistoryCleanupService> logger)
    {
        _scopes = scopes;
        _stream = stream;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_options.CleanupInterval);
        try
        {
            var moreWork = false;
            do
            {
                moreWork = false;
                try
                {
                    using var scope = _scopes.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<SignalingDbContext>();
                    var pending = await context.SessionSnapshotCleanups
                        .Where(item => item.StreamKey == _stream.StreamKey)
                        .OrderBy(item => item.Position).Take(100).ToListAsync(stoppingToken);
                    if (pending.Count > 0)
                    {
                        await _stream.ConfirmHistoryAsync(pending, stoppingToken);
                        context.SessionSnapshotCleanups.RemoveRange(pending);
                        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(stoppingToken);
                        moreWork = pending.Count == 100;
                    }
                    moreWork |= await _stream.CleanupAsync(stoppingToken) == 100;
                }
                catch (UnitOfWorkConcurrencyException)
                {
                    moreWork = false;
                    _logger.LogDebug("Подтверждения истории уже обработаны другим экземпляром Signaling");
                }
                catch (Exception error) when (error is not OperationCanceledException)
                {
                    moreWork = false;
                    _logger.LogError(error, "Не удалось очистить сохранённые снимки сессий");
                }
            } while (moreWork || await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }
}
