using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs.Account
{
    /// <summary>
    /// Запрос на регистрацию. Роль не передаётся — новый пользователь всегда обычный,
    /// права выдаются claims токена.
    /// </summary>
    /// <param name="Login">Логин</param>
    /// <param name="Password">Пароль в открытом виде — хешируется на сервере</param>
    /// <param name="ConfirmPassword">Подтверждение пароля</param>
    /// <param name="Name">Имя</param>
    /// <param name="Surname">Фамилия</param>
    /// <param name="Gender">Пол</param>
    /// <param name="Email">Электронная почта</param>
    /// <param name="Phone">Телефон</param>
    public record RegisterRequestDto(
        string Login,
        string Password,
        string ConfirmPassword,
        string Name,
        string Surname,
        Gender Gender,
        string Email,
        string Phone);
}
