using FluentValidation;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RemoteAccess.Signaling.Application.Features.Sessions.Models;
using RemoteAccess.Signaling.Clients.Signaling;
using RemoteAccess.Signaling.Domain.Models.Sessions;
using RemoteAccess.Signaling.Infrastructure.Redis;

namespace RemoteAccess.Signaling.Infrastructure.Services;

public sealed class SessionNotificationService : BackgroundService
{
    private readonly RedisSessionStream _stream;
    private readonly ISignalingNotifier _notifier;
    private readonly ILogger<SessionNotificationService> _logger;
    private readonly SessionOptions _options;
    private readonly string _readerId;
    private string _position = "0-0";

    public SessionNotificationService(RedisSessionStream stream, ISignalingNotifier notifier,
        LocalConnections local, IOptions<SessionOptions> options, ILogger<SessionNotificationService> logger)
    {
        _stream = stream;
        _notifier = notifier;
        _readerId = local.NodeId;
        _options = options.Value;
        _logger = logger;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        _position = await _stream.RegisterReaderAsync(_readerId, cancellationToken);
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var heartbeatLifetime = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
        var heartbeat = RenewReaderAsync(heartbeatLifetime.Token);
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var entries = await _stream.ReadAsync(Volatile.Read(ref _position), stoppingToken);
                    foreach (var entry in entries)
                    {
                        if (entry.Value is { } record)
                        {
                            RemoteSession session;
                            try
                            {
                                session = record.ToDomain();
                            }
                            catch (ValidationException error)
                            {
                                _logger.LogError(error, "Пропущена некорректная запись сессии {EntryId}", entry.Id);
                                Volatile.Write(ref _position, entry.Id);
                                continue;
                            }
                            if (session.State == SessionState.Pending)
                                await _notifier.IncomingRequest(session);
                            else
                                await _notifier.SessionUpdated(session);
                        }
                        Volatile.Write(ref _position, entry.Id);
                    }
                    if (entries.Count > 0)
                        await _stream.AdvanceReaderAsync(_readerId, Volatile.Read(ref _position), stoppingToken);
                    else
                        await Task.Delay(TimeSpan.FromMilliseconds(100), stoppingToken);
                }
                catch (Exception error) when (error is not OperationCanceledException)
                {
                    _logger.LogError(error, "Не удалось отправить изменения сессий");
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        finally
        {
            await heartbeatLifetime.CancelAsync();
            try { await heartbeat; }
            catch (OperationCanceledException) when (heartbeatLifetime.IsCancellationRequested) { }
            try { await _stream.RemoveReaderAsync(_readerId, CancellationToken.None); }
            catch (Exception error) { _logger.LogWarning(error, "Не удалось снять регистрацию читателя потока сессий"); }
        }
    }

    private async Task RenewReaderAsync(CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(_options.StreamReaderLease / 3);
        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            try
            {
                // Отправка уведомления может занимать время; аренда продлевается независимо от неё.
                await _stream.AdvanceReaderAsync(_readerId, Volatile.Read(ref _position), cancellationToken);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                _logger.LogError(error, "Не удалось продлить аренду читателя потока сессий");
            }
        }
    }
}
