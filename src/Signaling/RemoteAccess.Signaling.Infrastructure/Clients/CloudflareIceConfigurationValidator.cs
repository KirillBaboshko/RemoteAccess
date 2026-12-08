using System.Globalization;
using System.Text.RegularExpressions;
using FluentValidation;
using RemoteAccess.Signaling.Clients.Ice.Models;
using RemoteAccess.Signaling.Domain.Exceptions;

namespace RemoteAccess.Signaling.Infrastructure.Clients;

public sealed class CloudflareIceConfigurationValidator : AbstractValidator<IceConfigurationModel>
{
    private static readonly Regex IceUrl = new(
        @"\A(?<scheme>stuns?|turns?):(?<host>\[[^\]]+\]|[^:/?#@\s]+)(?::(?<port>[0-9]+))?(?<transport>\?transport=(?:udp|tcp))?\z",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public CloudflareIceConfigurationValidator()
    {
        RuleFor(x => x.IceServers).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(ValidationErrorMessages.IceUrlsRequired)
            .Must(servers => servers.Any(server => server?.Urls?.Any(IsTurnUrl) == true))
            .WithMessage(ValidationErrorMessages.TurnUrlInvalid);
        RuleForEach(x => x.IceServers).NotNull().WithMessage(ValidationErrorMessages.IceUrlsRequired)
            .ChildRules(server =>
            {
                server.RuleFor(x => x.Urls).NotEmpty().WithMessage(ValidationErrorMessages.IceUrlsRequired);
                server.RuleForEach(x => x.Urls).Must(IsValidUrl).WithMessage(ValidationErrorMessages.TurnUrlInvalid);
                server.RuleFor(x => x.Username).NotEmpty().WithMessage(ValidationErrorMessages.TurnCredentialsRequired)
                    .When(x => x.Urls?.Any(IsTurnUrl) == true);
                server.RuleFor(x => x.Credential).NotEmpty().WithMessage(ValidationErrorMessages.TurnCredentialsRequired)
                    .When(x => x.Urls?.Any(IsTurnUrl) == true);
            });
    }

    private static bool IsTurnUrl(string? value) => value?.StartsWith("turn", StringComparison.OrdinalIgnoreCase) == true;

    private static bool IsValidUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var match = IceUrl.Match(value);
        if (!match.Success) return false;
        if (!IsTurnUrl(value) && match.Groups["transport"].Success) return false;
        var host = match.Groups["host"].Value;
        var hostType = Uri.CheckHostName(host.Trim('[', ']'));
        if (host.StartsWith('[') ? hostType != UriHostNameType.IPv6
            : hostType is not (UriHostNameType.Dns or UriHostNameType.IPv4)) return false;
        return !match.Groups["port"].Success || int.TryParse(match.Groups["port"].Value,
            NumberStyles.None, CultureInfo.InvariantCulture, out var port) && port is > 0 and <= 65535;
    }
}
