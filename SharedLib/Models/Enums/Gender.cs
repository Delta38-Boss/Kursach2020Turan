using System.ComponentModel;
using System.Text.Json.Serialization;

namespace SharedLib.Models.Enums
{
    /// <summary>
    /// Пол пользователя.
    /// В старом проекте хранился текстом с подписи радиокнопки.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter<Gender>))]
    public enum Gender
    {
        [Description("Мужской")]
        Male,

        [Description("Женский")]
        Female
    }
}
