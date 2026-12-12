using BookStore.Api.Data;
using BookStore.Api.DTOs;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Services;

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> GetAllAsync(CancellationToken ct = default);
    Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookDto> CreateAsync(BookRequest request, CancellationToken ct = default);
    /// <summary>Возвращает null, если книга не найдена.</summary>
    Task<BookDto?> UpdateAsync(int id, BookRequest request, CancellationToken ct = default);
    /// <summary>Возвращает false, если книга не найдена.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Работа с книгами: доступ к данным через EF Core, преобразование в DTO.</summary>
public class BookService(AppDbContext db) : IBookService
{
    public async Task<IReadOnlyList<BookDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Books
            .AsNoTracking()
            .OrderBy(b => b.Id)
            // Проекция прямо в SQL: читаем только нужные поля
            .Select(b => new BookDto(b.Id, b.Title, b.Author, b.Year, b.Price))
            .ToListAsync(ct);

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var book = await db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, ct);
        return book is null ? null : ToDto(book);
    }

    public async Task<BookDto> CreateAsync(BookRequest request, CancellationToken ct = default)
    {
        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Year = request.Year,
            Price = request.Price
        };

        db.Books.Add(book);
        await db.SaveChangesAsync(ct);   // после сохранения EF присваивает Id

        return ToDto(book);
    }

    public async Task<BookDto?> UpdateAsync(int id, BookRequest request, CancellationToken ct = default)
    {
        var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (book is null)
            return null;

        book.Title = request.Title;
        book.Author = request.Author;
        book.Year = request.Year;
        book.Price = request.Price;

        await db.SaveChangesAsync(ct);
        return ToDto(book);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        // ExecuteDeleteAsync выполняет один SQL DELETE, без загрузки сущности
        var deleted = await db.Books.Where(b => b.Id == id).ExecuteDeleteAsync(ct);
        return deleted > 0;
    }

    private static BookDto ToDto(Book b) => new(b.Id, b.Title, b.Author, b.Year, b.Price);
}
