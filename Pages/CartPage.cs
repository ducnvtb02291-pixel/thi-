using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Page Object cho trang giỏ hàng (/cart.html).
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("cart.html") && WaitVisible(_pageTitle).Displayed;

    public int GetItemCount()
    {
        WaitVisible(_pageTitle);
        return FindElements(_cartItems).Count;
    }

    public IReadOnlyList<string> GetItemNames()
    {
        WaitVisible(_pageTitle);
        return FindElements(_cartItemNames).Select(el => el.Text).ToList();
    }

    public void ClickCheckout() => Click(_checkoutButton);

    public void Checkout() => ClickCheckout();
}
