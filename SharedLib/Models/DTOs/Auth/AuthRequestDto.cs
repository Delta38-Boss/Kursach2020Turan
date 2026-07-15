namespace SharedLib.Models.DTOs.Auth
{
    /// <summary>
    /// Запрос на аутентификацию.
    /// </summary>
    /// <param name="Login">Логин</param>
    /// <param name="HashedPassword">Хэш пароля</param>
    public record AuthRequestDto(
        string Login,
        string HashedPassword);
}
