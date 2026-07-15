namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Страница результатов выборки.
    /// </summary>
    /// <typeparam name="T">Модель элемента</typeparam>
    /// <param name="Items">Элементы текущей страницы</param>
    /// <param name="Total">Всего элементов, удовлетворяющих фильтру</param>
    /// <param name="Page">Номер текущей страницы, с единицы</param>
    /// <param name="PageSize">Размер страницы</param>
    public record PagedResult<T>(
        IReadOnlyList<T> Items,
        int Total,
        int Page,
        int PageSize);
}
