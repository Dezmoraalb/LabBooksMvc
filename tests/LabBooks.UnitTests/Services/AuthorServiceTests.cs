using LabBooks.UnitTests.Helpers;
using LabBooks.Web.Models;
using LabBooks.Web.Services;

namespace LabBooks.UnitTests.Services;

public class AuthorServiceTests
{
    [Fact]
    public async Task CreateAsync_NameWithSpaces_SavesTrimmedName()
    {
        // Arrange
        using var db = TestDb.Create();
        var service = new AuthorService(db);

        // Act
        var result = await service.CreateAsync(new Author { FullName = "  Леся Українка  ", Country = "Україна" });

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Леся Українка", db.Authors.Single().FullName);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAuthorsSortedByName()
    {
        using var db = TestDb.Create();
        TestDb.AddAuthor(db, "Сергій Жадан");
        TestDb.AddAuthor(db, "Іван Багряний");
        TestDb.AddAuthor(db, "Леся Українка");
        var service = new AuthorService(db);

        var authors = await service.GetAllAsync();

        Assert.Equal(new[] { "Іван Багряний", "Леся Українка", "Сергій Жадан" },
            authors.Select(a => a.FullName).ToArray());
    }

    [Fact]
    public async Task UpdateAsync_ExistingAuthor_ChangesNameAndCountry()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db, "Kent Beck");
        var service = new AuthorService(db);

        var result = await service.UpdateAsync(new Author { Id = author.Id, FullName = "Kent Beck", Country = "США" });

        Assert.True(result.Success);
        Assert.Equal("США", db.Authors.Single().Country);
    }

    [Fact]
    public async Task DeleteAsync_AuthorWithoutBooks_RemovesAuthor()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        var service = new AuthorService(db);

        var result = await service.DeleteAsync(author.Id);

        Assert.True(result.Success);
        Assert.Empty(db.Authors);
    }

    [Fact]
    public async Task DeleteAsync_AuthorWithBooks_ReturnsErrorAndKeepsAuthor()
    {
        using var db = TestDb.Create();
        var author = TestDb.AddAuthor(db);
        TestDb.AddBook(db, author);
        var service = new AuthorService(db);

        var result = await service.DeleteAsync(author.Id);

        Assert.False(result.Success);
        Assert.Equal("Автора не можна видалити, бо в каталозі є його книги", result.Error);
        Assert.Single(db.Authors);
    }

    [Fact]
    public async Task DeleteAsync_UnknownAuthor_ReturnsError()
    {
        using var db = TestDb.Create();
        var service = new AuthorService(db);

        var result = await service.DeleteAsync(7);

        Assert.False(result.Success);
        Assert.Equal("Автора не знайдено", result.Error);
    }
}
