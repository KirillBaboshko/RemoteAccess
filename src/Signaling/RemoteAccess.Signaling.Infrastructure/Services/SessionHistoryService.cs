using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using RemoteAccess.Common.Data;
using RemoteAccess.Common.Redis.Abstractions;
using RemoteAccess.Signaling.Domain.Models.Sessions;
using RemoteAccess.Signaling.Domain.Repositories;
using RemoteAccess.Signaling.Infrastructure.Database;
using RemoteAccess.Signaling.Infrastructure.Database.Models;
using RemoteAccess.Signaling.Infrastructure.Redis;
using RemoteAccess.Signaling.Infrastructure.Redis.Models;

namespace RemoteAccess.Signaling.Infrastructure.Services;

public sealed class SessionHistoryService : BackgroundService
{
    private readonly RedisSessionStream _stream;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<SessionHistoryService> _logger;

    public SessionHistoryService(RedisSessionStream stream,
        IServiceScopeFactory scopes, ILogger<SessionHistoryService> logger)
    {
        _stream = stream;
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        string? position = null;
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    position ??= await LoadPositionAsync(stoppingToken);
                    var entries = await _stream.ReadAsync(position, stoppingToken);
                    if (entries.Count > 0)
                        position = await SaveBatchAsync(position, entries, stoppingToken);
                    else
                        await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
                catch (Exception error) when (error is UnitOfWorkConcurrencyException ||
                    error is DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } })
                {
                    position = null;
                    _logger.LogDebug("Позиция истории обновлена другим экземпляром Signaling");
                    await Task.Delay(TimeSpan.FromMilliseconds(100), stoppingToken);
                }
                catch (Exception error) when (error is not OperationCanceledException)
                {
                    _logger.LogError(error, "Не удалось сохранить историю сессий");
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
    }

    private async Task<string> LoadPositionAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopes.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SignalingDbContext>();
        return await context.SessionHistoryCheckpoints.AsNoTracking()
            .Where(item => item.StreamKey == _stream.StreamKey)
            .Select(item => item.Position).SingleOrDefaultAsync(cancellationToken) ?? "0-0";
    }

    private async Task<string> SaveBatchAsync(string position,
        IReadOnlyList<RedisStreamEntry<RedisSessionRecord>> entries, CancellationToken cancellationToken)
    {
        using var scope = _scopes.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<SignalingDbContext>();
        var checkpoint = await context.SessionHistoryCheckpoints
            .SingleOrDefaultAsync(item => item.StreamKey == _stream.StreamKey, cancellationToken);
        if (checkpoint is null)
        {
            checkpoint = new SessionHistoryCheckpoint { StreamKey = _stream.StreamKey };
            context.SessionHistoryCheckpoints.Add(checkpoint);
        }
        if (checkpoint.Position != position) return checkpoint.Position;

        var repository = scope.ServiceProvider.GetRequiredService<ISessionHistoryRepository>();
        foreach (var entry in entries)
        {
            if (entry.Value is not { } record) continue;
            RemoteSession session;
            try
            {
                session = record.ToDomain();
            }
            catch (ValidationException error)
            {
                _logger.LogError(error, "Пропущена некорректная запись сессии {EntryId}", entry.Id);
                continue;
            }
            await repository.SaveAsync(session, cancellationToken);
            if (session.State is SessionState.Rejected or SessionState.Ended or SessionState.Expired)
            {
                context.SessionSnapshotCleanups.Add(new SessionSnapshotCleanup
                {
                    StreamKey = _stream.StreamKey, Position = entry.Id, SessionId = session.Id
                });
            }
        }
        checkpoint.Position = entries[^1].Id;
        // История, позиция и подтверждения очистки сохраняются одной транзакцией EF.
        await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync(cancellationToken);
        return checkpoint.Position;
    }
}
