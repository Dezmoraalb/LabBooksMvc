using OpenQA.Selenium;

namespace LabBooks.UiTests;

[Collection("Web app")]
public class OrderTests : UiTestBase
{
    public OrderTests(AppFixture app) : base(app) { }

    private void FillOrder(string customer, string quantity)
    {
        Type("#CustomerName", customer);
        Type("#Quantity", quantity);
        Click("#confirm-btn");
    }

    [Fact]
    public void UI14_OrderBook_StockDecreasesByQuantity()
    {
        OpenBookFromCatalog("Тигролови");
        var stockBefore = StockOnDetailsPage();
        var customer = Unique("Олена Коваль");

        Click("#order-btn");
        FillOrder(customer, "2");

        Assert.Equal("Замовлення оформлено", Find("#message").Text);
        Assert.Contains(customer, Texts(".order-customer"));
        OpenBookFromCatalog("Тигролови");
        Assert.Equal(stockBefore - 2, StockOnDetailsPage());
    }

    [Fact]
    public void UI15_OrderMoreThanStock_ShowsErrorAndOrderIsNotCreated()
    {
        OpenBookFromCatalog("Test-Driven Development: By Example");
        var stock = StockOnDetailsPage();

        Click("#order-btn");
        FillOrder("Андрій Мельник", (stock + 1).ToString());

        Assert.Contains($"На складі лише {stock} шт.", Find("#form-errors").Text);
        OpenBookFromCatalog("Test-Driven Development: By Example");
        Assert.Equal(stock, StockOnDetailsPage());
    }

    [Fact]
    public void UI16_CancelOrder_BookReturnsToStock()
    {
        OpenBookFromCatalog("Лісова пісня");
        var stockBefore = StockOnDetailsPage();
        var customer = Unique("Марія Шевчук");
        Click("#order-btn");
        FillOrder(customer, "1");
        Find("#message");

        var row = Driver.FindElements(By.CssSelector(".order-row"))
            .First(r => r.FindElement(By.CssSelector(".order-customer")).Text == customer);
        row.FindElement(By.CssSelector(".cancel-order")).Click();
        ClickAndWaitForNewPage("#confirm-cancel");

        Assert.Equal("Замовлення скасовано", Find("#message").Text);
        Assert.DoesNotContain(customer, Texts(".order-customer"));
        OpenBookFromCatalog("Лісова пісня");
        Assert.Equal(stockBefore, StockOnDetailsPage());
    }

    [Fact]
    public void UI17_OutOfStockBook_HasNoOrderButton()
    {
        OpenBookFromCatalog("Інтернат");

        Assert.Equal("Немає в наявності", Find("#out-of-stock").Text);
        Assert.Empty(Driver.FindElements(By.Id("order-btn")));
    }

    [Fact]
    public void UI18_OrderWithEmptyCustomerName_ShowsValidationMessage()
    {
        OpenBookFromCatalog("Кобзар");
        Click("#order-btn");

        FillOrder("", "1");

        Assert.Equal("Вкажіть ім'я покупця", ValidationMessage("CustomerName"));
        Assert.Contains("/Orders/Create", Driver.Url);
    }
}
