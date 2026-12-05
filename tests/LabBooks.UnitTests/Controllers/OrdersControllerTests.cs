using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Controllers;
using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LabBooks.UnitTests.Controllers;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orders = new();
    private readonly Mock<IBookService> _books = new();

    private OrdersController CreateController() => new OrdersController(_orders.Object, _books.Object).WithTempData();

    [Fact]
    public async Task Create_Get_UnknownBook_ReturnsNotFound()
    {
        // Arrange
        _books.Setup(b => b.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Book?)null);
        var controller = CreateController();

        // Act
        var result = await controller.Create(bookId: 50);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_Post_Success_RedirectsToOrdersList()
    {
        _orders.Setup(o => o.CreateAsync(1, "Іван Петренко", 2)).ReturnsAsync(ServiceResult.Ok());
        var controller = CreateController();

        var result = await controller.Create(new Order { BookId = 1, CustomerName = "Іван Петренко", Quantity = 2 });

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        _orders.Verify(o => o.CreateAsync(1, "Іван Петренко", 2), Times.Once);
    }

    [Fact]
    public async Task Create_Post_ServiceFails_ReturnsViewWithError()
    {
        _orders.Setup(o => o.CreateAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(ServiceResult.Fail("Книги немає в наявності"));
        _books.Setup(b => b.GetByIdAsync(1)).ReturnsAsync(new Book { Id = 1, Title = "Інтернат", Stock = 0 });
        var controller = CreateController();

        var result = await controller.Create(new Order { BookId = 1, CustomerName = "Іван Петренко", Quantity = 1 });

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<Order>(view.Model);
        Assert.Equal("Інтернат", model.Book!.Title);
        Assert.Equal("Книги немає в наявності", controller.ModelState[""]!.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task DeleteConfirmed_CallsCancelOnceAndRedirects()
    {
        _orders.Setup(o => o.CancelAsync(5)).ReturnsAsync(ServiceResult.Ok());
        var controller = CreateController();

        var result = await controller.DeleteConfirmed(5);

        Assert.IsType<RedirectToActionResult>(result);
        _orders.Verify(o => o.CancelAsync(5), Times.Once);
        Assert.Equal("Замовлення скасовано", controller.TempData["Message"]);
    }
}
