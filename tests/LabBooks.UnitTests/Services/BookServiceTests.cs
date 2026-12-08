using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Models;
using LabBooks.Web.Services;

namespace LabBooks.UnitTests.Services;

public class BookServiceTests
{
    [Fact]
    public async Task GetAllAsync_NoFilter_ReturnsAllBooksSortedByTitle()
    {
        // Arrange
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author, "Тигролови", "9789660351875");
        TestDb.AddBook(db, author, "Кобзар", "9789660372412");
        var service = new BookService(db);

        // Act
        var books = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, books.Count);
        Assert.Equal("Кобзар", books[0].Title);
        Assert.Equal("Тигролови", books[1].Title);
    }

    [Fact]
    public async Task GetAllAsync_FilterByType_ReturnsOnlyThisType()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author, "Кобзар", "9789660372412", type: BookType.Fiction);
        TestDb.AddBook(db, author, "Clean Code", "9786177580149", type: BookType.NonFiction);
        var service = new BookService(db);

        var books = await service.GetAllAsync(type: BookType.NonFiction);

        var book = Assert.Single(books);
        Assert.Equal("Clean Code", book.Title);
    }

    [Theory]
    [InlineData("кобзар")]
    [InlineData("CLEAN")]
    public async Task GetAllAsync_SearchInDifferentCase_FindsBook(string search)
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author, "Кобзар", "9789660372412");
        TestDb.AddBook(db, author, "Clean Code", "9786177580149");
        var service = new BookService(db);

        var books = await service.GetAllAsync(search);

        var book = Assert.Single(books);
        Assert.StartsWith(search, book.Title, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("кобзар")]
    [InlineData("КОБЗАР")]
    [InlineData("Кобзар")]
    public async Task GetAllAsync_SqliteDatabase_SearchIgnoresCaseOfUkrainianTitle(string search)
    {
        // Arrange: та сама база, що й у застосунку (SQLite)
        using var db = TestDb.CreateSqlite();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author, "Кобзар", "9789660372412");
        TestDb.AddBook(db, author, "Clean Code", "9786177580149");
        var service = new BookService(db);

        // Act
        var books = await service.GetAllAsync(search);

        // Assert
        var book = Assert.Single(books);
        Assert.Equal("Кобзар", book.Title);
    }

    [Fact]
    public async Task GetAllAsync_SearchWithoutMatches_ReturnsEmptyList()
    {
        using var db = TestDb.Create();
        TestDb.AddBook(db, TestDb.AddAuthor(db));
        var service = new BookService(db);

        var books = await service.GetAllAsync("Гаррі Поттер");

        Assert.Empty(books);
    }

    [Fact]
    public async Task CreateAsync_ValidBook_SavesBookWithNormalizedIsbn()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        var service = new BookService(db);
        var book = new Book
        {
            Title = "  Кобзар ", Isbn = "978-966-03-7241-2", AuthorId = author.Id, Price = 320, Stock = 5
        };

        var result = await service.CreateAsync(book);

        Assert.True(result.Success);
        var saved = Assert.Single(db.Books);
        Assert.Equal("Кобзар", saved.Title);
        Assert.Equal("9789660372412", saved.Isbn);
    }

    [Fact]
    public async Task CreateAsync_InvalidIsbn_ReturnsErrorAndDoesNotSave()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        var service = new BookService(db);
        var book = new Book { Title = "Кобзар", Isbn = "12345", AuthorId = author.Id, Price = 320 };

        var result = await service.CreateAsync(book);

        Assert.False(result.Success);
        Assert.Contains("ISBN", result.Error);
        Assert.Empty(db.Books);
    }

    [Fact]
    public async Task CreateAsync_DuplicateIsbn_ReturnsError()
    {
        // Arrange: у каталозі вже є книга з таким ISBN
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author, "Кобзар", "9789660372412");
        var service = new BookService(db);
        var copy = new Book { Title = "Кобзар (нове видання)", Isbn = "978-966-03-7241-2", AuthorId = author.Id, Price = 350 };

        // Act
        var result = await service.CreateAsync(copy);

        // Assert
        Assert.False(result.Success);
        Assert.Single(db.Books);
    }

    [Fact]
    public async Task CreateAsync_UnknownAuthor_ReturnsError()
    {
        using var db = TestDb.Create();
        var service = new BookService(db);
        var book = new Book { Title = "Кобзар", Isbn = "9789660372412", AuthorId = 42, Price = 320 };

        var result = await service.CreateAsync(book);

        Assert.False(result.Success);
        Assert.Equal("Обраного автора не існує", result.Error);
    }

    [Fact]
    public async Task UpdateAsync_ExistingBook_ChangesPriceAndStock()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        var book = TestDb.AddBook(db, author, price: 320, stock: 10);
        var service = new BookService(db);
        var changed = new Book
        {
            Id = book.Id, Title = book.Title, Isbn = book.Isbn, AuthorId = author.Id, Price = 299.90m, Stock = 4
        };

        var result = await service.UpdateAsync(changed);

        Assert.True(result.Success);
        Assert.Equal(299.90m, db.Books.Single().Price);
        Assert.Equal(4, db.Books.Single().Stock);
    }

    [Fact]
    public async Task UpdateAsync_UnknownBook_ReturnsError()
    {
        using var db = TestDb.Create();
        var service = new BookService(db);

        var result = await service.UpdateAsync(new Book { Id = 100, Title = "Нема", Isbn = "9789660372412" });

        Assert.False(result.Success);
        Assert.Equal("Книгу не знайдено", result.Error);
    }

    [Fact]
    public async Task DeleteAsync_BookWithoutOrders_RemovesBook()
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db));
        var service = new BookService(db);

        var result = await service.DeleteAsync(book.Id);

        Assert.True(result.Success);
        Assert.Empty(db.Books);
    }

    [Fact]
    public async Task DeleteAsync_BookWithOrders_ReturnsErrorAndKeepsBook()
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db));
        TestDb.AddOrder(db, book);
        var service = new BookService(db);

        var result = await service.DeleteAsync(book.Id);

        Assert.False(result.Success);
        Assert.Single(db.Books);
    }
}
