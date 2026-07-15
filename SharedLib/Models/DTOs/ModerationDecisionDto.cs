using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Решение администратора по записи. Комментарий попадает в сообщение автору записи.
    /// </summary>
    /// <param name="Decision">Новый статус записи</param>
    /// <param name="Comment">Примечание администратора, необязательное</param>
    public record ModerationDecisionDto(
        ListingStatus Decision,
        string? Comment = null);
}
