using SharedLib.Models.Enums;

namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Фильтр поиска по объявлениям и заявкам. Общий для обоих списков.
    /// Заменяет восемь ручных веток построения WHERE из старого проекта.
    /// Незаданные поля в фильтрацию не участвуют.
    /// </summary>
    /// <param name="CityGuid">Город. null — все города</param>
    /// <param name="PriceMin">Нижняя граница цены, включительно</param>
    /// <param name="PriceMax">Верхняя граница цены, включительно</param>
    /// <param name="Rooms">Количество комнат</param>
    /// <param name="Statuses">Статусы модерации. null — только подтверждённые</param>
    /// <param name="OnlyMine">Только записи текущего пользователя</param>
    /// <param name="Page">Номер страницы, с единицы</param>
    /// <param name="PageSize">Размер страницы</param>
    public record ListingFilterDto(
        Guid? CityGuid = null,
        decimal? PriceMin = null,
        decimal? PriceMax = null,
        int? Rooms = null,
        IReadOnlyList<ListingStatus>? Statuses = null,
        bool OnlyMine = false,
        int Page = 1,
        int PageSize = 20);
}
