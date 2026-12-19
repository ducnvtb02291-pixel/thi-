using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Page Object cho Checkout Step 1 (checkout-step-one.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CheckoutStepOnePage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/checkout-step-one.html");

    public void FillForm(string firstName, string lastName, string postalCode)
    {
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
    }

    public void ClickContinue() => Click(_continueButton);

    public string GetErrorMessage() => GetText(_errorBanner);
}
