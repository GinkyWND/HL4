using BookStore.Api.Data;
using BookStore.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// База данных (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Бизнес-логика регистрируется через интерфейс (DI)
builder.Services.AddScoped<IBookService, BookService>();

builder.Services.AddControllers();

// OpenAPI-документ: /openapi/v1.json
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapControllers();

// Создаём БД при первом запуске (таблицы и начальные данные из HasData)
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.Run();
