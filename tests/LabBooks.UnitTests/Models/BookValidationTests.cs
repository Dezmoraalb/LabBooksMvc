using System.ComponentModel.DataAnnotations;
using LabBooks.Web.Models;

namespace LabBooks.UnitTests.Models;

// Перевірка атрибутів валідації моделі Book (ті самі правила працюють у формі)
public class BookValidationTests
{
    private static List<ValidationResult> Validate(Book book)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(book, new ValidationContext(book), results, validateAllProperties: true);
        return results;
    }

    private static Book ValidBook() => new()
    {
        Title = "Кобзар", Isbn = "9789660372412", AuthorId = 1, Price = 320, Stock = 5
    };

    [Fact]
    public void ValidBook_HasNoValidationErrors()
    {
        var errors = Validate(ValidBook());

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10000.01)]
    public void Price_OutOfRange_GivesValidationError(double price)
    {
        // Arrange
        var book = ValidBook();
        book.Price = (decimal)price;

        // Act
        var errors = Validate(book);

        // Assert
        var error = Assert.Single(errors);
        Assert.Equal("Ціна має бути від 0.01 до 10000 грн", error.ErrorMessage);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(10000)]
    public void Price_OnBoundary_IsValid(double price)
    {
        var book = ValidBook();
        book.Price = (decimal)price;

        Assert.Empty(Validate(book));
    }
}
