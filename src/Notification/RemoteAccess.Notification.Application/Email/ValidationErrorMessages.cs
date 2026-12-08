namespace RemoteAccess.Notification.Application.Email;

public static class ValidationErrorMessages
{
    public const string RequestRequired = "Отсутствуют данные запроса";
    public const string OperationRequired = "Требуется идентификатор операции";
    public const string UserRequired = "Требуется идентификатор пользователя";
    public const string TicketRequired = "Требуется идентификатор подтверждения";
    public const string EmailInvalid = "Укажите корректный адрес почты";
    public const string CodeInvalid = "Код должен содержать 6 цифр";
    public const string SmtpSettingsInvalid = "Некорректные настройки SMTP";
    public const string SettingsInvalid = "Проверьте секрет, срок действия, интервал отправки и лимит попыток в EmailCodes";
    public const string VerificationResultInvalid = "Неизвестный результат проверки кода";
    public const string RedisScriptMissing = "Отсутствует Redis-скрипт {0}";
    public const string DeliveryInProgress = "Письмо уже отправляется другим обработчиком";
    public const string DeliveryTimeoutInvalid = "Таймаут отправки письма должен составлять от 1 до 60 секунд";
}
