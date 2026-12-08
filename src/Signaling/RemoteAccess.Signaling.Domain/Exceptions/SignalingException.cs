using RemoteAccess.Common.Errors;

namespace RemoteAccess.Signaling.Domain.Exceptions;

public sealed class SignalingException : ApplicationErrorException
{
    public SignalingException(string message, ErrorKind kind = ErrorKind.Conflict, string? code = null,
        Exception? innerException = null) : base(kind, message, code, innerException)
    {
    }
}
