using System.Runtime.CompilerServices;

namespace LabBooks.UiTests;

[Collection("Web app")]
public class BookTests : UiTestBase
{
    public BookTests(AppFixture app) : base(app) { }

    // заповнює форму книги; порожній рядок означає «поле не заповнювати»
    private void FillBookForm(string title, string isbn, string author = "Сергій Жадан", string price = "199.50", string stock = "3")
    {
        Type("#Title", title);
        Type("#Isbn", isbn);
        if (author != "")
            Choose("#AuthorId", author);
        Choose("#Type", "Художня");
        Type("#Price", price);
        Type("#Stock", stock);
    }

    // чекаємо, поки або спрацює валідація, або браузер перейде на іншу сторінку
    private void WaitForResult(string field)
    {
        Wait().Until(d => !d.Url.Contains("/Create") && !d.Url.Contains("/Edit") || ValidationMessage(field) != "");
    }

    private void CreateBook(string title, string isbn, [CallerMemberName] string testName = "")
    {
        Open("/Books/Create", testName);
        FillBookForm(title, isbn);
        Click("#save-btn");
        Find("#message");
    }

    [Fact]
    public void UI05_CreateBook_ValidData_BookAppearsInCatalog()
    {
        var title = Unique("Тестова книга");
        Open("/Books/Create");

        FillBookForm(title, "978-617-120-345-7");
        Click("#save-btn");

        Assert.Equal($"Книгу «{title}» додано", Find("#message").Text);
        Assert.Contains(title, Texts(".book-title"));
    }

    [Fact]
    public void UI06_CreateBook_EmptyTitle_ShowsValidationMessage()
    {
        Open("/Books/Create");

        FillBookForm("", "9786171203464");
        Click("#save-btn");
        WaitForResult("Title");

        Assert.EndsWith("/Books/Create", Driver.Url);
        Assert.Equal("Вкажіть назву книги", ValidationMessage("Title"));
    }

    [Fact]
    public void UI07_CreateBook_NegativePrice_ShowsValidationMessage()
    {
        Open("/Books/Create");

        FillBookForm(Unique("Книга з від'ємною ціною"), "9786171203471", price: "-10");
        Click("#save-btn");
        WaitForResult("Price");

        Assert.EndsWith("/Books/Create", Driver.Url);
        Assert.Equal("Ціна має бути від 0.01 до 10000 грн", ValidationMessage("Price"));
    }

    [Fact]
    public void UI08_CreateBook_InvalidIsbn_ShowsServerError()
    {
        Open("/Books/Create");

        FillBookForm(Unique("Книга з поганим ISBN"), "9786171203472");
        Click("#save-btn");

        Assert.Contains("Некоректний ISBN", Find("#form-errors").Text);
    }

    [Fact]
    public void UI09_EditBook_ChangePrice_NewPriceOnDetailsPage()
    {
        var title = Unique("Книга для редагування");
        CreateBook(title, "9786171203488");
        OpenBookFromCatalog(title);

        Click("#edit-btn");
        Type("#Price", "450.00");
        Click("#save-btn");

        Assert.Equal("Зміни збережено", Find("#message").Text);
        Assert.Equal("450.00 грн", Find("#price").Text);
    }

    [Fact]
    public void UI10_DeleteBook_BookDisappearsFromCatalog()
    {
        var title = Unique("Книга для видалення");
        CreateBook(title, "9786171203495");
        OpenBookFromCatalog(title);

        Click("#delete-btn");
        Click("#confirm-delete");

        Assert.Equal("Книгу видалено", Find("#message").Text);
        Assert.DoesNotContain(title, Texts(".book-title"));
    }
}
