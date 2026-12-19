using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

public class InventoryPage : BasePage
{
    private readonly By _backpackAdd = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10)
        : base(driver, timeoutSeconds) { }

    public void AddBackpackToCart() => Click(_backpackAdd);

    public void OpenCart() => Click(_cartLink);
}
