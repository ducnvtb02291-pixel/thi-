using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

public class CartPage : BasePage
{
    private readonly By _checkout = By.CssSelector("[data-test='checkout']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10)
        : base(driver, timeoutSeconds) { }

    public void Checkout() => Click(_checkout);
}
