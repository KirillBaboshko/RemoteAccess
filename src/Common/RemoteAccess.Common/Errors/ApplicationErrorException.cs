namespace RemoteAccess.Common.Errors;

/// <summary>Ожидаемая ошибка с сообщением, которое разрешено передавать клиенту.</summary>
public class ApplicationErrorException(ErrorKind kind, string message, string? code = null,
    Exception? innerException = null) : Exception(message, innerException)
{
    public ErrorKind Kind { get; } = kind;
    public string Code { get; } = code ?? ErrorCodes.For(kind);
    public IReadOnlyDictionary<string, string[]>? Errors { get; init; }
}
