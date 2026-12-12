using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.DTOs;

/// <summary>Ответ API: книга.</summary>
public record BookDto(int Id, string Title, string Author, int Year, decimal Price);

/// <summary>Запрос на создание или изменение книги. Атрибуты проверяются автоматически ([ApiController]).</summary>
public record BookRequest(
    [property: Required(ErrorMessage = "Название обязательно.")]
    [property: StringLength(200, MinimumLength = 1, ErrorMessage = "Название: до 200 символов.")]
    string Title,

    [property: Required(ErrorMessage = "Автор обязателен.")]
    [property: StringLength(100, MinimumLength = 2, ErrorMessage = "Автор: от 2 до 100 символов.")]
    string Author,

    [property: Range(1450, 2100, ErrorMessage = "Год: от 1450 до 2100.")]
    int Year,

    [property: Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Цена: от 0.01 до 1 000 000.")]
    decimal Price);
