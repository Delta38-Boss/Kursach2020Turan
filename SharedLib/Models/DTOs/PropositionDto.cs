using SharedLib.Models.DTOs.Account;
using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Объявление о жилье (владелец предлагает).
    /// Модель используется и на чтение, и на запись: при создании и обновлении
    /// сервер игнорирует поля, которыми владеет сам — <paramref name="PropositionGuid"/>,
    /// <paramref name="Status"/>, <paramref name="CreatedAt"/> и <paramref name="Owner"/>.
    /// Владелец определяется по JWT-токену, статус при записи всегда сбрасывается в Wait.
    /// </summary>
    /// <param name="PropositionGuid">Идентификатор объявления</param>
    /// <param name="Address">Адрес</param>
    /// <param name="City">Город</param>
    /// <param name="LivingArea">Жилая площадь, кв. метров</param>
    /// <param name="Rooms">Количество комнат</param>
    /// <param name="Price">Цена</param>
    /// <param name="Floor">Этаж</param>
    /// <param name="FloorsCount">Этажей в доме</param>
    /// <param name="State">Состояние жилья</param>
    /// <param name="Description">Описание</param>
    /// <param name="Status">Статус модерации</param>
    /// <param name="CreatedAt">Дата создания</param>
    /// <param name="Owner">Владелец. В списках не заполняется, приходит только в детальном ответе</param>
    public record PropositionDto(
        Guid PropositionGuid,
        string Address,
        CityDto City,
        decimal LivingArea,
        int Rooms,
        decimal Price,
        int Floor,
        int FloorsCount,
        string State,
        string Description,
        ListingStatus Status,
        DateTimeOffset CreatedAt,
        UserDto? Owner = null);
}
