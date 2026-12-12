using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
            entity.Property(b => b.Price).HasPrecision(18, 2);

            // Начальные данные: появляются вместе с созданием таблицы
            entity.HasData(
                new Book { Id = 1, Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Year = 1967, Price = 750m },
                new Book { Id = 2, Title = "Преступление и наказание", Author = "Фёдор Достоевский", Year = 1866, Price = 650m },
                new Book { Id = 3, Title = "Евгений Онегин", Author = "Александр Пушкин", Year = 1833, Price = 400m });
        });
    }
}
