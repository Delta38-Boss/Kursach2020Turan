namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Город. В старом проекте название дублировалось текстом в каждую запись
    /// при живой таблице cities — здесь это отдельная сущность.
    /// </summary>
    /// <param name="CityGuid">Идентификатор города</param>
    /// <param name="Name">Название</param>
    public record CityDto(
        Guid CityGuid,
        string Name);
}
