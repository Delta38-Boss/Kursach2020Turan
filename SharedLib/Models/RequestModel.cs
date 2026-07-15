using SharedLib.Helpers;
using System.Text.Json;

namespace SharedLib.Models;

public record RequestModel<T>
{
    public string AppName { get; init; }
    public T? Data { get; init; }
    public string Sign { get; init; }

    public RequestModel(T data, string appName, string salt)
    {
        Data = data;
        AppName = appName;
        Sign = SignHelper.CreateSign(JsonSerializer.Serialize(data), salt);
    }
   
}
