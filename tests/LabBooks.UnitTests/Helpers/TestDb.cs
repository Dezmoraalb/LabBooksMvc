using LabBooks.Web.Data;
using LabBooks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LabBooks.UnitTests.Helpers;

// Допоміжні методи: окрема база в пам'яті для кожного тесту і швидке додавання даних
public static class TestDb
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    // справжній SQLite у пам'яті: поводиться як база застосунку, на відміну від InMemory
    public static AppDbContext CreateSqlite()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var db = new AppDbContext(options);
        db.Database.OpenConnection(); // база живе, поки відкрите з'єднання
        db.Database.EnsureCreated();
        return db;
    }

    public static Author AddAuthor(AppDbContext db, string name = "Тарас Шевченко")
    {
        var author = new Author { FullName = name, Country = "Україна" };
        db.Authors.Add(author);
        db.SaveChanges();
        return author;
    }

    public static Book AddBook(AppDbContext db, Author author, string title = "Кобзар",
        string isbn = "9789660372412", int stock = 10, BookType type = BookType.Fiction, decimal price = 320)
    {
        var book = new Book
        {
            Title = title, AuthorId = author.Id, Isbn = isbn, Stock = stock, Type = type, Price = price
        };
        db.Books.Add(book);
        db.SaveChanges();
        return book;
    }

    public static Order AddOrder(AppDbContext db, Book book, string customer = "Іван Петренко", int quantity = 1)
    {
        var order = new Order
        {
            BookId = book.Id, CustomerName = customer, Quantity = quantity, CreatedAt = DateTime.Now
        };
        db.Orders.Add(order);
        db.SaveChanges();
        return order;
    }
}
