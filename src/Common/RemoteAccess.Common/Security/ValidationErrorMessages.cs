namespace RemoteAccess.Common.Security;

public static class ValidationErrorMessages
{
    public const string RequestRateLimited = "Слишком много запросов, попробуйте позже";
    public const string RequestLimiterUnavailable = "Проверка ограничения запросов временно недоступна";
    public const string RequestLimitsInvalid = "Ограничения частоты запросов должны быть больше нуля";
    public const string UserIdMissingFromToken = "В токене отсутствует корректный идентификатор пользователя";
}
