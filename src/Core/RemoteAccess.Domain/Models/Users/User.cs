using RemoteAccess.Common.Errors;
using ValidationErrorMessages = RemoteAccess.Domain.Models.Ecxeptions.ValidationErrorMessages;
namespace RemoteAccess.Domain.Models.Users;

using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;
using RemoteAccess.Domain.Models.Devices;

/// <summary>
/// Пользователь
/// </summary>
public class User : IdentityUser<Guid>
{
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

    public void SetPassword(IPasswordHasher<User> hasher, string password)
    {
        PasswordHash = hasher.HashPassword(this, password);
        PasswordSalt = string.Empty;
    }

    public PasswordVerificationResult VerifyPassword(IPasswordHasher<User> hasher, string password)
    {
        if (string.IsNullOrEmpty(PasswordHash)) return PasswordVerificationResult.Failed;
        if (string.IsNullOrEmpty(PasswordSalt))
            return hasher.VerifyHashedPassword(this, PasswordHash, password);

        var candidate = SHA256.HashData(Encoding.UTF8.GetBytes(password + PasswordSalt));
        Span<byte> stored = stackalloc byte[32];
        return Convert.TryFromBase64String(PasswordHash, stored, out var size) && size == stored.Length
            && CryptographicOperations.FixedTimeEquals(candidate, stored)
            ? PasswordVerificationResult.SuccessRehashNeeded
            : PasswordVerificationResult.Failed;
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
