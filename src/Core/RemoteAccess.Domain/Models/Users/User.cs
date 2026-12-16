using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
namespace RemoteAccess.Domain.Models.Users;

using RemoteAccess.Domain.Models.Devices;

/// <summary>
/// Пользователь
/// </summary>
public class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>
    /// Strongly-typed идентификатор пользователя
    /// </summary>
    public UserId UserId => new UserId(Id);
    
    public UserEmail UserEmail => new UserEmail(Email ?? string.Empty, IsEmailConfirmed);
    
    /// <summary>
    /// Соль пароля
    /// </summary>
    public string PasswordSalt { get; private set; }

    /// <summary>
    /// Дата регистрации
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата последнего обновления
    /// </summary>
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// Email подтвержден
    /// </summary>
    public bool IsEmailConfirmed { get; private set; }
    
    /// <summary>
    /// Коллекция устройств пользователя
    /// </summary>
    public IReadOnlyCollection<Device> Devices => _devices;
    private readonly List<Device> _devices;

    /// <summary>
    /// Конструктор для EF Core
    /// </summary>
    private User()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        PasswordSalt = string.Empty;
        _devices = new();
    }

    /// <summary>
    /// Конструктор для создания пользователя
    /// </summary>
    public User(string email)
    {
        Id = Guid.NewGuid();
        Email = email.ToLowerInvariant();
        PasswordSalt = string.Empty;
        _devices = new();
        CreatedAt = DateTime.UtcNow;
    }

    public void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        PasswordSalt = string.Empty;
        MarkAsUpdated();
    }

    /// <summary>
    /// Подтверждение email
    /// </summary>
    public void ConfirmEmail()
    {
        IsEmailConfirmed = true;
        MarkAsUpdated();
    }
    
    /// <summary>
    /// Добавить устройство пользователю
    /// </summary>
    public void AddDevice(Device device)
    {
        if (device.OwnerId != UserId)
        {
            throw new ApplicationErrorException(ErrorKind.Forbidden, ValidationErrorMessages.DeviceNotOwnedByUser,
                "device_owner_required");
        }
        _devices.Add(device);
        MarkAsUpdated();
    }
    
    /// <summary>
    /// Удалить устройство у пользователя
    /// </summary>
    public void RemoveDevice(Device device)
    {
        if (device.OwnerId != UserId)
        {
            throw new ApplicationErrorException(ErrorKind.Forbidden, ValidationErrorMessages.DeviceNotOwnedByUser,
                "device_owner_required");
        }
        _devices.Remove(device);
        MarkAsUpdated();
    }

    /// <summary>
    /// Помечает пользователя как обновлённого
    /// </summary>
    private void MarkAsUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
