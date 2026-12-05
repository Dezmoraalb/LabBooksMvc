using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Controllers;
using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LabBooks.UnitTests.Controllers;

public class BooksControllerTests
{
    private readonly Mock<IBookService> _books = new();
    private readonly Mock<IAuthorService> _authors = new();

    public BooksControllerTests()
    {
        // список авторів потрібен формам створення і редагування
        _authors.Setup(a => a.GetAllAsync()).ReturnsAsync(new List<Author> { new() { Id = 1, FullName = "Тарас Шевченко" } });
    }

    private BooksController CreateController() => new BooksController(_books.Object, _authors.Object).WithTempData();

    private static Book ValidBook() => new()
    {
        Title = "Кобзар", Isbn = "9789660372412", AuthorId = 1, Price = 320, Stock = 5
    };

    [Fact]
    public async Task Index_ReturnsViewWithBooksFromService()
    {
        // Arrange
        var books = new List<Book> { ValidBook() };
        _books.Setup(s => s.GetAllAsync("кобзар", BookType.Fiction)).ReturnsAsync(books);
        var controller = CreateController();

        // Act
        var result = await controller.Index("кобзар", BookType.Fiction);

        // Assert
        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(books, view.Model);
        _books.Verify(s => s.GetAllAsync("кобзар", BookType.Fiction), Times.Once);
    }

    [Fact]
    public async Task Details_UnknownId_ReturnsNotFound()
    {
        _books.Setup(s => s.GetByIdAsync(77)).ReturnsAsync((Book?)null);
        var controller = CreateController();

        var result = await controller.Details(77);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_Post_InvalidModel_ReturnsViewAndDoesNotCallService()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError("Title", "Вкажіть назву книги");
        var book = ValidBook();

        var result = await controller.Create(book);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(book, view.Model);
        _books.Verify(s => s.CreateAsync(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task Create_Post_ValidBook_RedirectsToIndex()
    {
        _books.Setup(s => s.CreateAsync(It.IsAny<Book>())).ReturnsAsync(ServiceResult.Ok());
        var controller = CreateController();

        var result = await controller.Create(ValidBook());

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Книгу «Кобзар» додано", controller.TempData["Message"]);
    }

    [Fact]
    public async Task Create_Post_ServiceFails_ReturnsViewWithModelError()
    {
        _books.Setup(s => s.CreateAsync(It.IsAny<Book>())).ReturnsAsync(ServiceResult.Fail("Некоректний ISBN"));
        var controller = CreateController();

        var result = await controller.Create(ValidBook());

        Assert.IsType<ViewResult>(result);
        Assert.False(controller.ModelState.IsValid);
        Assert.Equal("Некоректний ISBN", controller.ModelState[""]!.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task DeleteConfirmed_ServiceFails_RedirectsToDetailsWithError()
    {
        _books.Setup(s => s.DeleteAsync(3)).ReturnsAsync(ServiceResult.Fail("Книгу не можна видалити, бо на неї є замовлення"));
        var controller = CreateController();

        var result = await controller.DeleteConfirmed(3);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Details", redirect.ActionName);
        Assert.Equal("Книгу не можна видалити, бо на неї є замовлення", controller.TempData["Error"]);
    }
}
