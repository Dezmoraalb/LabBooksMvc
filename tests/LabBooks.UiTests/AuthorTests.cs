using OpenQA.Selenium;

namespace LabBooks.UiTests;

[Collection("Web app")]
public class AuthorTests : UiTestBase
{
    public AuthorTests(AppFixture app) : base(app) { }

    [Fact]
    public void UI11_CreateAuthor_AuthorAppearsInList()
    {
        var name = Unique("Ліна Костенко");
        Open("/Authors/Create");

        Type("#FullName", name);
        Type("#Country", "Україна");
        Click("#save-btn");

        Assert.Equal($"Автора «{name}» додано", Find("#message").Text);
        Assert.Contains(name, Texts(".author-name"));
    }

    [Fact]
    public void UI12_CreateAuthor_TooShortName_ShowsValidationMessage()
    {
        Open("/Authors/Create");

        Type("#FullName", "А");
        Click("#save-btn");

        Assert.Equal("Ім'я має містити від 2 до 100 символів", ValidationMessage("FullName"));
        Assert.EndsWith("/Authors/Create", Driver.Url);
    }

    [Fact]
    public void UI13_DeleteAuthorWithBooks_ShowsErrorAndKeepsAuthor()
    {
        Open("/Authors");
        var row = Driver.FindElements(By.CssSelector(".author-row"))
            .First(r => r.FindElement(By.CssSelector(".author-name")).Text == "Тарас Шевченко");

        row.FindElement(By.CssSelector(".delete-author")).Click();
        ClickAndWaitForNewPage("#confirm-delete");

        var errors = Driver.FindElements(By.Id("error"));
        Assert.True(errors.Count == 1, $"Немає повідомлення про помилку, відкрито сторінку «{Driver.Title}»");
        Assert.Contains("не можна видалити", errors[0].Text);
        Assert.Contains("Тарас Шевченко", Texts(".author-name"));
    }
}
