using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

public class CheckoutPage : BasePage
{
    private readonly By _firstName = By.CssSelector("[data-test='firstName']");
    private readonly By _lastName = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCode = By.CssSelector("[data-test='postalCode']");
    private readonly By _continue = By.CssSelector("[data-test='continue']");
    private readonly By _error = By.CssSelector("[data-test='error']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 10)
        : base(driver, timeoutSeconds) { }

    public void EnterInformation(string firstName, string lastName, string postalCode)
    {
        Type(_firstName, firstName);
        Type(_lastName, lastName);
        Type(_postalCode, postalCode);
    }

    public void Continue() => Click(_continue);

    public string GetErrorMessage() => GetText(_error);

    public bool IsOnOverviewPage() => WaitUrlContains("checkout-step-two.html");
}
