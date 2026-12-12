using BookStore.Api.DTOs;
using BookStore.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Api.Controllers;

/// <summary>REST-ресурс книг: /api/books</summary>
[ApiController]
[Route("api/books")]
public class BooksController(IBookService service) : ControllerBase
{
    /// <summary>Список всех книг. 200</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<BookDto>>> GetAll(CancellationToken ct)
    {
        var books = await service.GetAllAsync(ct);
        return Ok(books);
    }

    /// <summary>Книга по Id. 200 или 404</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken ct)
    {
        var book = await service.GetByIdAsync(id, ct);
        if (book is null)
            return NotFoundProblem(id);

        return Ok(book);
    }

    /// <summary>Создание книги. 201 с заголовком Location, 400 при ошибке валидации.</summary>
    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] BookRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Полное обновление книги. 200, 400 или 404.</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDto>> Update(int id, [FromBody] BookRequest request, CancellationToken ct)
    {
        var updated = await service.UpdateAsync(id, request, ct);
        if (updated is null)
            return NotFoundProblem(id);

        return Ok(updated);
    }

    /// <summary>Удаление книги. 204 или 404.</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await service.DeleteAsync(id, ct);
        if (!deleted)
            return NotFoundProblem(id);

        return NoContent();
    }

    /// <summary>Ответ 404 в формате RFC 7807 (ProblemDetails).</summary>
    private ActionResult NotFoundProblem(int id) =>
        Problem(
            title: "Ресурс не найден",
            detail: $"Книга с Id={id} не найдена.",
            statusCode: StatusCodes.Status404NotFound);
}
