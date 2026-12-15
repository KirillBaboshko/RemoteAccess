using System;
using System.Collections.Generic;
using System.Text;

namespace RemoteAccess.Domain.Models.Ecxeptions
{
    public static class ValidationErrorMessages
    {
        public const string DeviceRegistrationIdRequired = "Требуется идентификатор регистрации агента";
        public const string DeviceKeyInvalid = "Требуется ключ агента: 32 случайных байта в виде 64 шестнадцатеричных символов";
        public const string DeviceAgentRejected = "Учётные данные агента недействительны или отозваны";
        public const string DeviceRegistrationConflict = "Идентификатор регистрации уже использован с другими данными";
        public const string DeviceRegistrationImmutable = "Для этого устройства необходимо использовать сохранённый идентификатор регистрации";
        public const string DeviceAgentVersionInvalid = "Версия ключа агента не может быть отрицательной";
        public const string DeviceAgentVersionConflict = "Ключ агента уже изменён, получите актуальное состояние устройства";
        public const string DeviceStatusInvalid = "Разрешена установка только статуса Online или Offline";
        /// <summary>
        /// Требуется название продукта
        /// </summary>
        public const string DeviceOwnerIdRequired = "Требуется идентификатор пользователя устройства";
        public const string DeviceIdRequired = "Требуется идентификатор устройства";
        public const string DeviceIdInvalid = "Некорректный идентификатор устройства";
        public const string DeviceNotFound = "Устройство не найдено";
        public const string GrpcRequestFailed = "Не удалось выполнить внутренний запрос устройств";
        public const string DeviceNameRequired = "Требуется название устройства";
        public const string DeviceSearchRequired = "Укажите полный идентификатор устройства для поиска";
        public const string DeviceInvalidPlatformType = "Недопустимый тип платформы устройства";
        public const string DeviceOwnerNotFound = "Владелец устройства не найден";
        public const string DeviceOwnerMismatch = "Владелец устройства не совпадает с авторизованным пользователем";
        public const string DeviceNotOwnedByUser = "Устройство не принадлежит пользователю";
        public const string DeviceRemovedDuringStatusUpdate = "Устройство удалено во время обновления статуса";
        public const string DeviceAvailabilityUnavailable = "Не удалось получить актуальную доступность устройств, попробуйте позже";
        public const string SignalingSettingsInvalid = "Некорректно настроены адрес или таймаут сервиса Signaling";
        public const string HistoryUnavailable = "История сеансов временно недоступна";
        public const string HistoryNotFound = "Запись истории не найдена";
        public const string RequestInvalid = "Некорректные параметры запроса";
        public const string UserNotFound = "Пользователь не найден";
        public const string UserIdRequired = "Требуется идентификатор пользователя";
        public const string UserIdMissingFromToken = Common.Security.ValidationErrorMessages.UserIdMissingFromToken;
        public const string UserIdNotNull = "Идентификатор пользователя не может быть пустым";
        /// <summary>
        /// Превышена максимальная длина
        /// </summary>
        public const string ExceededMaxLength = "Максимальная длина не должна превышать ";
        public const string DeviceNameMaxLength = ExceededMaxLength + "64 для названия устройства";
        public const string LoginMaxLength = ExceededMaxLength + "64 для логина";
        public const string PasswordMaxLength = ExceededMaxLength + "64 для пароля";

        /// <summary>
        /// Требуется пароль
        /// </summary>
        public const string PasswordRequired = "Требуется пароль";

        public const string EmailInvalid = "Укажите корректный адрес почты";
        public const string EmailAlreadyRegistered = "Этот адрес уже зарегистрирован";
        public const string EmailUnconfirmed = "Подтвердите адрес почты";
        public const string EmailCodeInvalid = "Код неверен или истёк";
        public const string ConfirmationRateLimited = "Слишком много запросов, попробуйте позже";
        public const string ConfirmationUnavailable = "Сервис подтверждения почты временно недоступен";
        public const string ConfirmationTicketInvalid = "Войдите заново для подтверждения почты";
        public const string InvalidCredentials = "Неверный логин или пароль";
        public const string DatabaseConnectionRequired = "Не задана строка подключения ConnectionStrings:Database";
        public const string DatabaseUnavailable = "База данных временно недоступна, попробуйте позже";
        public const string JwtSecretRequired = "Не задан секрет подписи JWT";
        public const string SearchPageInvalid = "Укажите допустимый номер страницы, начиная с 1";
        public const string SearchPageSizeInvalid = "Размер страницы должен быть от 1 до 100";
        public const string HistoryStateInvalid = "Недопустимое состояние сеанса";

        /// <summary>
        /// Требуется логин
        /// </summary>
        public const string LoginRequired = "Требуется логин";


    }
}
