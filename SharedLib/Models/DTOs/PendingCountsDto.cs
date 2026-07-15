namespace SharedLib.Models.DTOs
{
    /// <summary>
    /// Счётчики для главного экрана. В старом проекте это были три отдельных запроса,
    /// продублированные в обработчиках Load и Activated.
    /// Кандидат на замену push-событием при переходе на SignalR.
    /// </summary>
    /// <param name="PendingPropositions">Объявлений ожидает модерации</param>
    /// <param name="PendingRequests">Заявок ожидает модерации</param>
    /// <param name="UnreadMessages">Непрочитанных сообщений</param>
    public record PendingCountsDto(
        int PendingPropositions,
        int PendingRequests,
        int UnreadMessages);
}
