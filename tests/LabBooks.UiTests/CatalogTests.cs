namespace LabBooks.UiTests;

[Collection("Web app")]
public class CatalogTests : UiTestBase
{
    public CatalogTests(AppFixture app) : base(app) { }

    [Fact]
    public void UI01_Catalog_ShowsBooksFromDatabase()
    {
        Open("/");

        Assert.Equal("Каталог книг", Find("h1").Text);
        var titles = Texts(".book-title");
        Assert.True(titles.Count >= 8, $"У каталозі лише {titles.Count} книг");
        Assert.Contains("Кобзар", titles);
    }

    [Fact]
    public void UI02_FilterByType_ShowsOnlyNonFictionBooks()
    {
        Open("/");

        Choose("#type", "Нехудожня");
        ClickAndWaitForNewPage("#search-btn");

        var types = Texts(".book-type");
        Assert.NotEmpty(types);
        Assert.All(types, t => Assert.Equal("Нехудожня", t));
        Assert.Contains("Clean Code", Texts(".book-title"));
    }

    [Fact]
    public void UI03_SearchLowercaseUkrainianTitle_FindsBook()
    {
        Open("/");

        Type("#search", "кобзар");
        ClickAndWaitForNewPage("#search-btn");

        var titles = Texts(".book-title");
        Assert.Equal(new[] { "Кобзар" }, titles);
    }

    [Fact]
    public void UI04_SearchUnknownTitle_ShowsEmptyMessage()
    {
        Open("/");

        Type("#search", "Неіснуюча книга 404");
        ClickAndWaitForNewPage("#search-btn");

        Assert.Equal("Книг не знайдено", Find("#empty-message").Text);
    }
}
