using SharedLib.Models.DTOs.Account;

namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Сообщение пользователю. Адресат всегда текущий пользователь, поэтому в модели не указан.
    /// Клиент сообщения не составляет — они порождаются сервером (отклик на запись,
    /// смена статуса администратором, удаление записи администратором).
    /// Модель временная: при переходе на SignalR изменится транспорт, форма сообщения — нет.
    /// </summary>
    /// <param name="MessageGuid">Идентификатор сообщения</param>
    /// <param name="Header">Заголовок</param>
    /// <param name="Body">Текст сообщения</param>
    /// <param name="Date">Дата отправки</param>
    /// <param name="IsRead">Признак прочтения</param>
    /// <param name="From">Отправитель. В списках не заполняется, приходит только в детальном ответе</param>
    public record MessageDto(
        Guid MessageGuid,
        string Header,
        string Body,
        DateTimeOffset Date,
        bool IsRead,
        UserDto? From = null);
}
