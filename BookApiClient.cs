using System.Net.Http.Json;
using System.Text.Json;

namespace BookStore.Client.Api;

/// <summary>
/// Клиент для REST-ресурса /api/books.
/// Инкапсулирует URL, сериализацию и обработку ошибок, UI работает только с этим классом.
/// </summary>
public class BookApiClient(HttpClient http)
{
    private const string Route = "api/books";

    public async Task<IReadOnlyList<BookDto>> GetAllAsync(CancellationToken ct = default)
    {
        using var response = await http.GetAsync(Route, ct);
        return await ReadAsync<List<BookDto>>(response, ct);
    }

    public async Task<BookDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"{Route}/{id}", ct);
        return await ReadAsync<BookDto>(response, ct);
    }

    public async Task<BookDto> CreateAsync(BookRequest request, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync(Route, request, ct);
        return await ReadAsync<BookDto>(response, ct);
    }

    public async Task<BookDto> UpdateAsync(int id, BookRequest request, CancellationToken ct = default)
    {
        using var response = await http.PutAsJsonAsync($"{Route}/{id}", request, ct);
        return await ReadAsync<BookDto>(response, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.DeleteAsync($"{Route}/{id}", ct);
        await EnsureSuccessAsync(response, ct);
    }

    /// <summary>Проверяет статус и десериализует тело ответа.</summary>
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<T>(ct))!;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        throw new ApiException((int)response.StatusCode, await BuildMessageAsync(response, ct));
    }

    /// <summary>Достаёт понятное сообщение из ProblemDetails, если сервер его прислал.</summary>
    private static async Task<string> BuildMessageAsync(HttpResponseMessage response, CancellationToken ct)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDto>(ct);

            // Ошибки валидации полей (400)
            if (problem?.Errors is { Count: > 0 } errors)
                return string.Join("; ", errors.SelectMany(e => e.Value.Select(m => $"{e.Key}: {m}")));

            if (problem is not null && !string.IsNullOrWhiteSpace(problem.Detail))
                return problem.Detail;

            if (problem is not null && !string.IsNullOrWhiteSpace(problem.Title))
                return problem.Title;
        }
        catch (JsonException)
        {
            // Тело не JSON: покажем стандартный статус ниже
        }

        return $"HTTP {(int)response.StatusCode} {response.ReasonPhrase}";
    }
}
