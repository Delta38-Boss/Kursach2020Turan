using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs.Account
{
    /// <summary>
    /// Пользователь. Пароль наружу не отдаётся никогда.
    /// Роль в модели отсутствует — доступ определяется claims JWT-токена.
    /// </summary>
    /// <param name="UserGuid">Идентификатор пользователя</param>
    /// <param name="Name">Имя</param>
    /// <param name="Surname">Фамилия</param>
    /// <param name="Gender">Пол</param>
    /// <param name="Email">Электронная почта</param>
    /// <param name="Phone">Телефон</param>
    public record UserDto(
        Guid UserGuid,
        string Name,
        string Surname,
        Gender Gender,
        string Email,
        string Phone);
}
