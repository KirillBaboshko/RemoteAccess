using RemoteAccess.Signaling.Domain.Exceptions;
using RemoteAccess.Signaling.Domain.Models.Devices;
using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Signaling.Domain.Exceptions.ValidationErrorMessages;

namespace RemoteAccess.Signaling.Infrastructure.Redis.Models;

public sealed record RedisStateResult(string? Error, RedisSessionRecord? Session, RedisSessionRecord[]? Sessions,
    DeviceAvailability[]? Availability = null, Guid? DeviceId = null)
{
    public void EnsureSuccess()
    {
        if (Error is null) return;
        var (message, kind, code) = Error switch
        {
            "DeviceAgentRejected" => (ValidationErrorMessages.DeviceAgentRejected, ErrorKind.Forbidden, "device_agent_rejected"),
            "ConnectionCooldown" => (ValidationErrorMessages.ConnectionCooldown, ErrorKind.RateLimited, "connection_cooldown"),
            "ConnectionRateLimited" => (ValidationErrorMessages.ConnectionRateLimited, ErrorKind.RateLimited, "connection_rate_limited"),
            "ConnectionRequired" => (ValidationErrorMessages.ConnectionRequired, ErrorKind.Conflict, "connection_required"),
            "ConnectionAlreadyRegistered" => (ValidationErrorMessages.ConnectionAlreadyRegistered, ErrorKind.Conflict, "connection_already_registered"),
            "HostAlreadyRegistered" => (ValidationErrorMessages.HostAlreadyRegistered, ErrorKind.Conflict, "host_already_registered"),
            "SelfConnection" => (ValidationErrorMessages.SelfConnection, ErrorKind.Validation, "self_connection"),
            "DeviceOffline" => (ValidationErrorMessages.DeviceOffline, ErrorKind.Conflict, "device_offline"),
            "DeviceBusy" => (ValidationErrorMessages.DeviceBusy, ErrorKind.Conflict, "device_busy"),
            "RequestUnavailable" => (ValidationErrorMessages.RequestUnavailable, ErrorKind.NotFound, "request_unavailable"),
            "SessionUnavailable" => (ValidationErrorMessages.SessionUnavailable, ErrorKind.NotFound, "session_unavailable"),
            "WebRtcSenderInvalid" => (ValidationErrorMessages.WebRtcSenderInvalid, ErrorKind.Forbidden, "webrtc_sender_invalid"),
            "WebRtcSequenceInvalid" => (ValidationErrorMessages.WebRtcSequenceInvalid, ErrorKind.Conflict, "webrtc_sequence_invalid"),
            "NegotiationExpired" => (ValidationErrorMessages.NegotiationExpired, ErrorKind.Conflict, "negotiation_expired"),
            "ConnectionExpired" => (ValidationErrorMessages.ConnectionExpired, ErrorKind.Conflict, "connection_expired"),
            "ConnectionStateInvalid" => (ValidationErrorMessages.ConnectionStateInvalid, ErrorKind.Validation, "connection_state_invalid"),
            "ConnectionStateTransitionInvalid" => (ValidationErrorMessages.ConnectionStateTransitionInvalid, ErrorKind.Conflict, "connection_state_transition_invalid"),
            _ => throw new InvalidDataException(ValidationErrorMessages.UnexpectedError)
        };
        throw new SignalingException(message, kind, code);
    }
}
