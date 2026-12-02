namespace RemoteAccess.Notification.Application.Email;

public static class ValidationErrorMessages
{
    public const string SettingsInvalid = "Проверьте секрет, срок действия, интервал отправки и лимит попыток в EmailCodes";
    public const string VerificationResultInvalid = "Неизвестный результат проверки кода";
    public const string RedisScriptMissing = "Отсутствует Redis-скрипт {0}";
}
