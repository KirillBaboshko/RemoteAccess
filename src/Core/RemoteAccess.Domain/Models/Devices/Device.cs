using RemoteAccess.Domain.Models.Ecxeptions;
using RemoteAccess.Common.Domain;
using ApplicationErrorException = RemoteAccess.Common.Errors.ApplicationErrorException;
using ErrorKind = RemoteAccess.Common.Errors.ErrorKind;
using RemoteAccess.Domain.Models.Users;

namespace RemoteAccess.Domain.Models.Devices;

/// <summary>
/// Устройство для удаленного доступа
/// </summary>
public class Device : Entity<DeviceId, Guid>
{
    /// <summary>
    /// Идентификатор владельца устройства
    /// </summary>
    private Guid _ownerId;
    public UserId OwnerId => new(_ownerId);

    /// <summary>
    /// Название устройства
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Тип платформы устройства
    /// </summary>
    public PlatformType PlatformType { get; private set; }

    /// <summary>
    /// Статус устройства
    /// </summary>
    public DeviceStatus Status { get; private set; }
    public long StatusVersion { get; private set; }
    public Guid? RegistrationId { get; private set; }
    public byte[]? AgentKeyHash { get; private set; }
    public long AgentVersion { get; private set; }
    public bool IsAgentEnabled => AgentKeyHash is not null;

    /// <summary>
    /// Можно ли подключиться к устройству
    /// </summary>
    public bool IsCanConnected => Status == DeviceStatus.Online;

    /// <summary>
    /// Конструктор для EF Core
    /// </summary>
    private Device()
    {
    }

    /// <summary>
    /// Конструктор для создания устройства
    /// </summary>
    public Device(UserId ownerId, string name, PlatformType platformType)
    {
        Id = new DeviceId(Guid.NewGuid());
        _ownerId = (ownerId ?? throw new ArgumentNullException(nameof(ownerId))).Value;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        PlatformType = platformType;
        Status = DeviceStatus.Offline;
        CreatedAt = DateTime.UtcNow;
    }

    public Device(UserId ownerId, string name, PlatformType platformType, Guid registrationId, byte[] agentKeyHash)
        : this(ownerId, name, platformType)
    {
        RegistrationId = registrationId;
        AgentKeyHash = agentKeyHash.ToArray();
        AgentVersion = 1;
    }

    public void RevokeAgent()
    {
        if (!IsAgentEnabled) return;
        AgentKeyHash = null;
        AgentVersion++;
        Status = DeviceStatus.Offline;
        StatusVersion++;
        MarkAsUpdated();
    }

    public void UpdateAgentCredentials(Guid registrationId, byte[] keyHash)
    {
        if (RegistrationId.HasValue && RegistrationId != registrationId)
            throw new ApplicationErrorException(ErrorKind.Conflict, ValidationErrorMessages.DeviceRegistrationImmutable,
                "device_registration_immutable");
        RegistrationId = registrationId;
        AgentKeyHash = keyHash.ToArray();
        AgentVersion++;
        Status = DeviceStatus.Offline;
        StatusVersion++;
        MarkAsUpdated();
    }

    public void SetStatus(DeviceStatus status)
    {
        if (status is not (DeviceStatus.Online or DeviceStatus.Offline))
            throw new ApplicationErrorException(ErrorKind.Validation, ValidationErrorMessages.DeviceStatusInvalid);
        if (Status == status) return;
        Status = status;
        StatusVersion++;
        MarkAsUpdated();
    }

    /// <summary>
    /// Переключить статус устройства между Online и Offline
    /// </summary>
    public void ToggleStatus()
    {
        switch (Status)
        {
            case DeviceStatus.Online:
                Status = DeviceStatus.Offline;
                break;
            case DeviceStatus.Offline:
                Status = DeviceStatus.Online;
                break;
            default:
                return;
        }
        StatusVersion++;
        MarkAsUpdated();
    }

    /// <summary>
    /// Обновить название устройства
    /// </summary>
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ApplicationErrorException(ErrorKind.Validation, ValidationErrorMessages.DeviceNameRequired);

        Name = name;
        MarkAsUpdated();
    }
}
