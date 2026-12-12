namespace BookStore.Client.Api;

/// <summary>Сервер вернул ошибку (4xx/5xx). Содержит код и понятное сообщение.</summary>
public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
