using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentValidation;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using RemoteAccess.Signaling.Clients.Ice;
using RemoteAccess.Signaling.Clients.Ice.Models;
using RemoteAccess.Signaling.Domain.Exceptions;
using RemoteAccess.Signaling.Infrastructure.Settings;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;

namespace RemoteAccess.Signaling.Infrastructure.Clients;

public sealed class CloudflareIceConfigurationProvider : IIceConfigurationProvider, IDisposable
{
    private readonly IHttpClientFactory _clients;
    private readonly IceSettings _settings;
    private readonly TimeProvider _clock;
    private readonly IValidator<IceConfigurationModel> _validator;
    private readonly MemoryCache _cache = new(new MemoryCacheOptions { SizeLimit = 1024 });
    private readonly object _cacheLock = new();

    public CloudflareIceConfigurationProvider(IHttpClientFactory clients, IOptions<IceSettings> settings,
        TimeProvider clock, IValidator<IceConfigurationModel> validator)
    {
        _clients = clients;
        _settings = settings.Value;
        _clock = clock;
        _validator = validator;
    }

    public async Task<IceConfigurationModel> GetConfigurationAsync(Guid userId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Lazy<Task<IceConfigurationModel>> pending;
        lock (_cacheLock)
        {
            if (!_cache.TryGetValue(userId, out pending!))
            {
                pending = new(() => GenerateConfigurationAsync(userId));
                _cache.Set(userId, pending, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = _settings.Timeout + TimeSpan.FromSeconds(5),
                    Size = 1
                });
            }
        }

        return await pending.Value.WaitAsync(cancellationToken);
    }

    private async Task<IceConfigurationModel> GenerateConfigurationAsync(Guid userId)
    {
        try
        {
            var requestedAt = _clock.GetUtcNow();
            var ttl = (long)_settings.CredentialLifetime.TotalSeconds;
            using var client = _clients.CreateClient(nameof(CloudflareIceConfigurationProvider));
            using var request = new HttpRequestMessage(HttpMethod.Post,
                $"{Uri.EscapeDataString(_settings.KeyId)}/credentials/generate-ice-servers");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _settings.ApiToken);
            request.Content = JsonContent.Create(new { ttl });
            using var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var configuration = await response.Content.ReadFromJsonAsync<IceConfigurationModel>();
            if (configuration is null || !_validator.Validate(configuration).IsValid)
                throw new SignalingException(ValidationErrorMessages.TurnUnavailable, ErrorKind.Unavailable, "turn_unavailable");

            var expiresAt = requestedAt.AddSeconds(ttl);
            var remaining = expiresAt - _clock.GetUtcNow() - TimeSpan.FromSeconds(5);
            if (remaining <= TimeSpan.Zero)
                throw new SignalingException(ValidationErrorMessages.TurnUnavailable, ErrorKind.Unavailable, "turn_unavailable");
            var result = new IceConfigurationModel(configuration.IceServers, expiresAt.UtcDateTime);
            lock (_cacheLock)
            {
                _cache.Set(userId, new Lazy<Task<IceConfigurationModel>>(() => Task.FromResult(result)),
                    new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = remaining < _settings.CacheLifetime ? remaining : _settings.CacheLifetime,
                        Size = 1
                    });
            }
            return result;
        }
        catch (Exception error) when (error is HttpRequestException or OperationCanceledException or JsonException or NotSupportedException)
        {
            throw new SignalingException(ValidationErrorMessages.TurnUnavailable, ErrorKind.Unavailable, "turn_unavailable", error);
        }
    }

    public void Dispose() => _cache.Dispose();
}
