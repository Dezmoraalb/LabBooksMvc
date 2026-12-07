using System.Runtime.CompilerServices;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace LabBooks.UiTests;

// Спільні методи для UI-тестів: відкрити сторінку, знайти елемент, ввести текст
public abstract class UiTestBase : IDisposable
{
    protected readonly IWebDriver Driver;
    private string? _testName;

    protected UiTestBase(AppFixture app)
    {
        Driver = app.Driver;
    }

    protected void Open(string path, [CallerMemberName] string testName = "")
    {
        _testName ??= testName;
        Driver.Navigate().GoToUrl(AppFixture.BaseUrl + path);
    }

    protected WebDriverWait Wait(int seconds = 5) => new(Driver, TimeSpan.FromSeconds(seconds));

    // чекаємо, поки елемент з'явиться на сторінці
    protected IWebElement Find(string css)
    {
        return Wait().Until(d => d.FindElements(By.CssSelector(css)).FirstOrDefault());
    }

    protected List<string> Texts(string css)
    {
        return Driver.FindElements(By.CssSelector(css)).Select(e => e.Text).ToList();
    }

    protected void Type(string css, string text)
    {
        var input = Find(css);
        input.Clear();
        input.SendKeys(text);
    }

    protected void Click(string css) => Find(css).Click();

    // клік, після якого браузер має відкрити нову сторінку: чекаємо, поки стара зникне
    protected void ClickAndWaitForNewPage(string css)
    {
        var oldPage = Driver.FindElement(By.TagName("html"));
        Click(css);
        Wait().Until(_ => IsStale(oldPage));
    }

    private static bool IsStale(IWebElement element)
    {
        try
        {
            _ = element.TagName;
            return false;
        }
        catch (StaleElementReferenceException)
        {
            return true;
        }
    }

    protected void Choose(string css, string optionText) => new SelectElement(Find(css)).SelectByText(optionText);

    // текст помилки валідації під полем форми
    protected string ValidationMessage(string field)
    {
        return Driver.FindElements(By.CssSelector($"span[data-valmsg-for='{field}']")).FirstOrDefault()?.Text ?? "";
    }

    protected void OpenBookFromCatalog(string title, [CallerMemberName] string testName = "")
    {
        Open("/Books", testName);
        Driver.FindElement(By.LinkText(title)).Click();
        Find("#book-title");
    }

    protected int StockOnDetailsPage() => int.Parse(Find("#stock").Text);

    protected static string Unique(string prefix) => $"{prefix} {DateTime.Now:HHmmssfff}";

    // після кожного тесту зберігаємо знімок екрана (корисно, коли тест падає)
    public void Dispose()
    {
        var dir = Path.Combine(AppContext.BaseDirectory, "screenshots");
        Directory.CreateDirectory(dir);
        ((ITakesScreenshot)Driver).GetScreenshot().SaveAsFile(Path.Combine(dir, $"{_testName ?? "test"}.png"));
    }
}
