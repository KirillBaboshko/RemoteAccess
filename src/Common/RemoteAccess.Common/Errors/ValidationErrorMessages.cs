namespace RemoteAccess.Common.Errors;

public static class ValidationErrorMessages
{
    public const string RequestInvalid = "Некорректные параметры запроса";
    public const string FieldInvalid = "Укажите корректное значение поля";
    public const string Unauthorized = "Требуется авторизация";
    public const string Forbidden = "Недостаточно прав для выполнения операции";
    public const string NotFound = "Запрошенные данные не найдены";
    public const string Conflict = "Операция конфликтует с текущим состоянием данных";
    public const string RateLimited = "Слишком много запросов, попробуйте позже";
    public const string Unavailable = "Сервис временно недоступен, попробуйте позже";
    public const string DatabaseUnavailable = "База данных временно недоступна, попробуйте позже";
    public const string Unexpected = "Не удалось выполнить запрос, попробуйте позже";
    public const string MethodNotAllowed = "Метод запроса не поддерживается";
    public const string UnsupportedMediaType = "Формат содержимого запроса не поддерживается";
    public const string RequestTooLarge = "Превышен допустимый размер запроса";
    public const string NotAcceptable = "Запрошенный формат ответа не поддерживается";
}
