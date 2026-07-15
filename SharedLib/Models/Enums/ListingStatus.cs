using System.Text.Json.Serialization;

namespace SharedLib.Models.Enums
{
    /// <summary>
    /// Статус модерации записи (объявления или заявки).
    /// В старом проекте хранился строками 'wait' / 'confirm' / 'denied'.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<ListingStatus>))]
    public enum ListingStatus
    {
        /// <summary>Ожидает решения администратора.</summary>
        Wait,

        /// <summary>Подтверждена, видна всем.</summary>
        Confirmed,

        /// <summary>Отклонена.</summary>
        Denied
    }
}
