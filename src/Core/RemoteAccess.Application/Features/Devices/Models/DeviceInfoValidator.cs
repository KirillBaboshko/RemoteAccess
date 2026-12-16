using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Models
{
    public class DeviceInfoValidator : AbstractValidator<DeviceInfo>
    {
        /// <summary>
        /// Валидатор
        /// </summary>
        public static readonly DeviceInfoValidator Default = new();
        /// <summary>
        /// Конструктор
        /// </summary>
        public DeviceInfoValidator()
        {
            RuleFor(x => x.OwnerId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceOwnerIdRequired);
            RuleFor(x => x.RegistrationId).NotEmpty().WithMessage(ValidationErrorMessages.DeviceRegistrationIdRequired);
            RuleFor(x => x.DeviceKey).Must(Common.Security.DeviceKey.IsValid)
                .WithMessage(ValidationErrorMessages.DeviceKeyInvalid);
            RuleFor(x => x.Name).NotEmpty().WithMessage(ValidationErrorMessages.DeviceNameRequired)
                .MaximumLength(64).WithMessage(ValidationErrorMessages.DeviceNameMaxLength);
            RuleFor(x => x.PlatformType).IsInEnum().WithMessage(ValidationErrorMessages.DeviceInvalidPlatformType);
        }
    }
}
