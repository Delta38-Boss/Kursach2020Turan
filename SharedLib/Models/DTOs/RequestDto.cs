using SharedLib.Models.DTOs.Account;
using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Заявка на поиск жилья (заказчик ищет).
    /// Модель используется и на чтение, и на запись: при создании и обновлении
    /// сервер игнорирует поля, которыми владеет сам — <paramref name="RequestGuid"/>,
    /// <paramref name="Status"/>, <paramref name="CreatedAt"/> и <paramref name="Customer"/>.
    /// Заказчик определяется по JWT-токену, статус при записи всегда сбрасывается в Wait.
    /// </summary>
    /// <param name="RequestGuid">Идентификатор заявки</param>
    /// <param name="ShortDesc">Краткое описание — заголовок заявки</param>
    /// <param name="City">Город</param>
    /// <param name="Rooms">Требуемое количество комнат</param>
    /// <param name="Price">Верхняя граница цены</param>
    /// <param name="State">Желаемое состояние жилья</param>
    /// <param name="Description">Описание</param>
    /// <param name="Status">Статус модерации</param>
    /// <param name="CreatedAt">Дата создания</param>
    /// <param name="Customer">Заказчик. В списках не заполняется, приходит только в детальном ответе</param>
    public record RequestDto(
        Guid RequestGuid,
        string ShortDesc,
        CityDto City,
        int Rooms,
        decimal Price,
        string State,
        string Description,
        ListingStatus Status,
        DateTimeOffset CreatedAt,
        UserDto? Customer = null);
}
