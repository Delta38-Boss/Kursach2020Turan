using SharedLib.Models.DTOs.Account;

namespace SharedLib.Models.DTOs.Auth
{
    /// <summary>
    /// Результат успешной аутентификации.
    /// </summary>
    /// <param name="AccessToken">JWT-токен доступа</param>
    /// <param name="ExpiresAt">Момент истечения токена</param>
    /// <param name="User">Данные аутентифицированного пользователя</param>
    public record AuthResponseDto(
        string AccessToken,
        DateTimeOffset ExpiresAt,
        UserDto User);
}
