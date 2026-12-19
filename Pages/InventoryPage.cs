using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Page Object cho trang danh sách sản phẩm (/inventory.html).
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _addBackpackButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _shoppingCartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _shoppingCartBadge = By.CssSelector("[data-test='shopping-cart-badge']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("inventory.html") && WaitVisible(_pageTitle).Displayed;

    public void AddBackpackToCart()
    {
        WaitVisible(_addBackpackButton);
        Click(_addBackpackButton);
    }

    public int GetCartBadgeCount()
    {
        if (!IsVisible(_shoppingCartBadge))
        {
            return 0;
        }

        return int.TryParse(GetText(_shoppingCartBadge), out var count) ? count : 0;
    }

    public void GoToCart() => Click(_shoppingCartLink);

    public void OpenCart() => GoToCart();
}
