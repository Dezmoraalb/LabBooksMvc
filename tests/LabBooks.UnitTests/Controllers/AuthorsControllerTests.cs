using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Controllers;
using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LabBooks.UnitTests.Controllers;

public class AuthorsControllerTests
{
    private readonly Mock<IAuthorService> _authors = new();

    [Fact]
    public async Task Create_Post_InvalidModel_ReturnsViewAndDoesNotSave()
    {
        // Arrange
        var controller = new AuthorsController(_authors.Object).WithTempData();
        controller.ModelState.AddModelError("FullName", "Вкажіть ім'я автора");

        // Act
        var result = await controller.Create(new Author());

        // Assert
        Assert.IsType<ViewResult>(result);
        _authors.Verify(a => a.CreateAsync(It.IsAny<Author>()), Times.Never);
    }

    [Fact]
    public async Task DeleteConfirmed_Success_RedirectsToIndex()
    {
        _authors.Setup(a => a.DeleteAsync(2)).ReturnsAsync(ServiceResult.Ok());
        var controller = new AuthorsController(_authors.Object).WithTempData();

        var result = await controller.DeleteConfirmed(2);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Автора видалено", controller.TempData["Message"]);
    }
}
