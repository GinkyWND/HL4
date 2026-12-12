using System.Globalization;
using BookStore.Client.Api;

namespace BookStore.Client.Ui;

/// <summary>Консольное меню. Отвечает только за ввод и вывод, запросы выполняет BookApiClient.</summary>
public class ConsoleMenu(BookApiClient api)
{
    public async Task RunAsync()
    {
        while (true)
        {
            PrintMenu();
            var choice = Console.ReadLine()?.Trim();

            if (choice == "0")
                break;

            try
            {
                switch (choice)
                {
                    case "1": await ShowAllAsync(); break;
                    case "2": await ShowOneAsync(); break;
                    case "3": await CreateAsync(); break;
                    case "4": await UpdateAsync(); break;
                    case "5": await DeleteAsync(); break;
                    default: Console.WriteLine("Неизвестный пункт меню."); break;
                }
            }
            catch (ApiException ex)
            {
                // Ошибка от сервера: 404, 400 и т.д.
                Console.WriteLine($"Ошибка ({ex.StatusCode}): {ex.Message}");
            }
            catch (HttpRequestException)
            {
                Console.WriteLine("Не удалось подключиться к серверу. Убедитесь, что BookStore.Api запущен.");
            }

            Console.WriteLine();
        }

        Console.WriteLine("До свидания!");
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== Каталог книг ===");
        Console.WriteLine("1. Показать все книги");
        Console.WriteLine("2. Показать книгу по Id");
        Console.WriteLine("3. Добавить книгу");
        Console.WriteLine("4. Изменить книгу");
        Console.WriteLine("5. Удалить книгу");
        Console.WriteLine("0. Выход");
        Console.Write("Выберите пункт: ");
    }

    // ---------- Операции (CRUD) ----------

    private async Task ShowAllAsync()
    {
        var books = await api.GetAllAsync();
        if (books.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        PrintHeader();
        foreach (var book in books)
            PrintBook(book);
    }

    private async Task ShowOneAsync()
    {
        var id = AskId();
        var book = await api.GetByIdAsync(id);

        PrintHeader();
        PrintBook(book);
    }

    private async Task CreateAsync()
    {
        var created = await api.CreateAsync(ReadRequest());
        Console.WriteLine($"Книга создана с Id={created.Id}.");
    }

    private async Task UpdateAsync()
    {
        var id = AskId();

        // Сначала получаем текущие данные, чтобы пользователь мог оставить поля без изменений
        var current = await api.GetByIdAsync(id);
        var updated = await api.UpdateAsync(id, ReadRequest(current));

        Console.WriteLine("Книга обновлена:");
        PrintHeader();
        PrintBook(updated);
    }

    private async Task DeleteAsync()
    {
        var id = AskId();

        Console.Write("Удалить книгу? (y/n): ");
        if (!string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Отменено.");
            return;
        }

        await api.DeleteAsync(id);
        Console.WriteLine("Книга удалена.");
    }

    // ---------- Ввод ----------

    private static BookRequest ReadRequest(BookDto? current = null)
    {
        var title = Ask("Название", current?.Title);
        var author = Ask("Автор", current?.Author);
        var year = AskInt("Год", current?.Year);
        var price = AskDecimal("Цена", current?.Price);

        return new BookRequest(title, author, year, price);
    }

    /// <summary>Пустой ввод оставляет текущее значение (при изменении).</summary>
    private static string Ask(string label, string? current)
    {
        var suffix = current is null ? string.Empty : $" [{current}]";
        Console.Write($"{label}{suffix}: ");

        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) && current is not null ? current : input ?? string.Empty;
    }

    private static int AskInt(string label, int? current)
    {
        while (true)
        {
            var input = Ask(label, current?.ToString(CultureInfo.CurrentCulture));
            if (int.TryParse(input, NumberStyles.Integer, CultureInfo.CurrentCulture, out var value))
                return value;

            Console.WriteLine("Введите целое число.");
        }
    }

    private static decimal AskDecimal(string label, decimal? current)
    {
        while (true)
        {
            var input = Ask(label, current?.ToString(CultureInfo.CurrentCulture));
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out var value))
                return value;

            Console.WriteLine("Введите число (например, 750 или 750,50).");
        }
    }

    private static int AskId()
    {
        while (true)
        {
            Console.Write("Id книги: ");
            if (int.TryParse(Console.ReadLine(), out var id) && id > 0)
                return id;

            Console.WriteLine("Введите положительное целое число.");
        }
    }

    // ---------- Вывод ----------

    private static void PrintHeader() =>
        Console.WriteLine($"{"Id",-4} {"Название",-32} {"Автор",-24} {"Год",-6} {"Цена",10}");

    private static void PrintBook(BookDto b) =>
        Console.WriteLine($"{b.Id,-4} {Trim(b.Title, 32),-32} {Trim(b.Author, 24),-24} {b.Year,-6} {b.Price,10:N2}");

    /// <summary>Обрезает строку, чтобы таблица оставалась ровной.</summary>
    private static string Trim(string value, int max) =>
        value.Length <= max ? value : value[..(max - 1)] + "…";
}
