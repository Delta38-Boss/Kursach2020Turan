namespace SharedLib.Models
{
    /// <summary>
    /// Generic модель ответа, которая может содержать данные или сообщение об ошибке.
    /// </summary>
    /// <typeparam name="T">Модель данных</typeparam>
    public record ResponseModel<T>
    {
        public T? Data { get; init; }
        public string? ErrorMessage { get; init; }

        public ResponseModel(T data)
        {
            Data = data;
        }

        public ResponseModel(string errorMessage)
        {
            ErrorMessage = errorMessage;
        }
    }
}
