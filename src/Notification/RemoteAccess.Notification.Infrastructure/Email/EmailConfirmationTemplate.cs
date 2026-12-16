using System.Net;
using RemoteAccess.Common.Email;

namespace RemoteAccess.Notification.Infrastructure.Email;

internal static class EmailConfirmationTemplate
{
    public static string CreateText(string code, int lifetimeSeconds) => $"""
        ЛИНИЯ / REMOTE SYSTEM
        Подтвердите вашу почту

        Введите этот код на странице подтверждения в ЛИНИИ:

        {code}

        Срок действия: {FormatLifetime(lifetimeSeconds)} с момента запроса.
        Никому не сообщайте этот код.

        Если вы не создавали аккаунт в ЛИНИИ, просто проигнорируйте это письмо.
        Это автоматическое письмо. Отвечать на него не нужно.
        """;

    public static string CreateHtml(string code, int lifetimeSeconds) =>
        EmailTemplates.EmailConfirmation
            .Replace("{{Code}}", WebUtility.HtmlEncode(code), StringComparison.Ordinal)
            .Replace("{{Lifetime}}", FormatLifetime(lifetimeSeconds), StringComparison.Ordinal);

    private static string FormatLifetime(int seconds) =>
        seconds % 60 == 0 ? $"{seconds / 60} мин" : $"{seconds} сек";
}
