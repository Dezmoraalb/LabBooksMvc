using LabBooks.Web.Services;

namespace LabBooks.UnitTests.Services;

public class IsbnValidatorTests
{
    [Theory]
    [InlineData("9789660372412")]
    [InlineData("978-966-03-7241-2")]
    [InlineData("978 617 585 012 1")]
    public void IsValid_CorrectIsbn_ReturnsTrue(string isbn)
    {
        // Act
        var result = IsbnValidator.IsValid(isbn);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("9789660372413")]   // неправильна контрольна цифра
    [InlineData("978966037241")]    // 12 цифр
    [InlineData("97896603724120")]  // 14 цифр
    [InlineData("97896603724AB")]   // літери
    [InlineData("1234567890128")]   // не починається з 978/979
    [InlineData("")]
    [InlineData(null)]
    public void IsValid_WrongIsbn_ReturnsFalse(string? isbn)
    {
        var result = IsbnValidator.IsValid(isbn);

        Assert.False(result);
    }

    [Fact]
    public void Normalize_RemovesHyphensAndSpaces()
    {
        var result = IsbnValidator.Normalize(" 978-617 585-012-1 ");

        Assert.Equal("9786175850121", result);
    }
}
