using System.Text.Json.Serialization;

namespace RemoteAccess.Data.DataProviders.Sessions.Model;

public sealed record SessionHistoryModel(
    Guid SessionId,
    Guid SourceUserId,
    Guid TargetUserId,
    Guid? SourceDeviceId,
    Guid TargetDeviceId,
    [property: JsonConverter(typeof(JsonStringEnumConverter<SessionHistoryState>))] SessionHistoryState State,
    string? EndReason,
    DateTime CreatedAt,
    DateTime? AcceptedAt,
    DateTime? ConnectedAt,
    DateTime? EndedAt,
    double? DurationSeconds);
