namespace BookStore.Client.Api;

/// <summary>Книга, полученная от сервера.</summary>
public record BookDto(int Id, string Title, string Author, int Year, decimal Price);

/// <summary>Данные для создания или изменения книги.</summary>
public record BookRequest(string Title, string Author, int Year, decimal Price);

/// <summary>Формат ошибки RFC 7807 (ProblemDetails / ValidationProblemDetails).</summary>
public record ProblemDto(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
