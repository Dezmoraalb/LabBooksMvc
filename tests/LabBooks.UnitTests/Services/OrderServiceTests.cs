using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Services;

namespace LabBooks.UnitTests.Services;

public class OrderServiceTests
{
    [Fact]
    public async Task CreateAsync_BookInStock_CreatesOrderAndDecreasesStock()
    {
        // Arrange
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 10);
        var service = new OrderService(db);

        // Act
        var result = await service.CreateAsync(book.Id, "Іван Петренко", 2);

        // Assert
        Assert.True(result.Success);
        var order = Assert.Single(db.Orders);
        Assert.Equal("Іван Петренко", order.CustomerName);
        Assert.Equal(2, order.Quantity);
        Assert.Equal(8, db.Books.Single().Stock);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(6)]
    public async Task CreateAsync_QuantityOutOfRange_ReturnsError(int quantity)
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 10);
        var service = new OrderService(db);

        var result = await service.CreateAsync(book.Id, "Іван Петренко", quantity);

        Assert.False(result.Success);
        Assert.Empty(db.Orders);
        Assert.Equal(10, db.Books.Single().Stock);
    }

    [Fact]
    public async Task CreateAsync_QuantityMoreThanStock_ReturnsErrorAndKeepsStock()
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 2);
        var service = new OrderService(db);

        var result = await service.CreateAsync(book.Id, "Іван Петренко", 3);

        Assert.False(result.Success);
        Assert.Empty(db.Orders);
        Assert.Equal(2, db.Books.Single().Stock);
    }

    [Fact]
    public async Task CreateAsync_QuantityEqualsStock_StockBecomesZero()
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 3);
        var service = new OrderService(db);

        var result = await service.CreateAsync(book.Id, "Іван Петренко", 3);

        Assert.True(result.Success);
        Assert.Equal(0, db.Books.Single().Stock);
    }

    [Fact]
    public async Task CreateAsync_BookOutOfStock_ReturnsError()
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 0);
        var service = new OrderService(db);

        var result = await service.CreateAsync(book.Id, "Іван Петренко", 1);

        Assert.False(result.Success);
        Assert.Equal("Книги немає в наявності", result.Error);
    }

    [Fact]
    public async Task CreateAsync_UnknownBook_ReturnsError()
    {
        using var db = TestDb.Create();
        var service = new OrderService(db);

        var result = await service.CreateAsync(99, "Іван Петренко", 1);

        Assert.False(result.Success);
        Assert.Equal("Книгу не знайдено", result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task CreateAsync_EmptyCustomerName_ReturnsError(string? name)
    {
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db));
        var service = new OrderService(db);

        var result = await service.CreateAsync(book.Id, name, 1);

        Assert.False(result.Success);
        Assert.Empty(db.Orders);
    }

    [Fact]
    public async Task UpdateCustomerNameAsync_ExistingOrder_ChangesName()
    {
        using var db = TestDb.Create();
        var order = TestDb.AddOrder(db, TestDb.AddBook(db, TestDb.AddAuthor(db)), "Іван");
        var service = new OrderService(db);

        var result = await service.UpdateCustomerNameAsync(order.Id, " Іван Петренко ");

        Assert.True(result.Success);
        Assert.Equal("Іван Петренко", db.Orders.Single().CustomerName);
    }

    [Fact]
    public async Task CancelAsync_ExistingOrder_RemovesOrderAndReturnsStock()
    {
        // Arrange: було 5 книг, замовили 2 – залишилось 3
        using var db = TestDb.Create();
        var book = TestDb.AddBook(db, TestDb.AddAuthor(db), stock: 5);
        var service = new OrderService(db);
        await service.CreateAsync(book.Id, "Іван Петренко", 2);
        var orderId = db.Orders.Single().Id;

        // Act
        var result = await service.CancelAsync(orderId);

        // Assert: замовлення немає, книги повернулися на склад
        Assert.True(result.Success);
        Assert.Empty(db.Orders);
        Assert.Equal(5, db.Books.Single().Stock);
    }

    [Fact]
    public async Task CancelAsync_UnknownOrder_ReturnsError()
    {
        using var db = TestDb.Create();
        var service = new OrderService(db);

        var result = await service.CancelAsync(123);

        Assert.False(result.Success);
        Assert.Equal("Замовлення не знайдено", result.Error);
    }
}
