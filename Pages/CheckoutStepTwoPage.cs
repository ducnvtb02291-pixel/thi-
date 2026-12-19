using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Page Object cho trang xác nhận đơn hàng (/checkout-step-two.html).
/// </summary>
public class CheckoutStepTwoPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");

    public CheckoutStepTwoPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public bool IsLoaded() => WaitUrlContains("checkout-step-two.html") && WaitVisible(_finishButton).Displayed;

    public string GetTitle() => GetText(_pageTitle);

    public void ClickCancel() => Click(_cancelButton);
}
