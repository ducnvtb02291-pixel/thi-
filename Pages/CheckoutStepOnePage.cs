using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Page Object cho trang nhập thông tin giao hàng (/checkout-step-one.html).
/// Toàn bộ locator đặt private, sử dụng data-test ổn định.
/// </summary>
public class CheckoutStepOnePage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _cancelButton = By.CssSelector("[data-test='cancel']");
    private readonly By _errorBanner = By.CssSelector("[data-test='error']");

    public CheckoutStepOnePage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void Open(string baseUrl) => Driver.Navigate().GoToUrl($"{baseUrl.TrimEnd('/')}/checkout-step-one.html");

    public bool IsLoaded() => WaitUrlContains("checkout-step-one.html") && WaitVisible(_firstNameInput).Displayed;

    public void EnterFirstName(string firstName) => Type(_firstNameInput, firstName);

    public void EnterLastName(string lastName) => Type(_lastNameInput, lastName);

    public void EnterPostalCode(string postalCode) => Type(_postalCodeInput, postalCode);

    public void FillForm(string firstName, string lastName, string postalCode)
    {
        EnterFirstName(firstName);
        EnterLastName(lastName);
        EnterPostalCode(postalCode);
    }

    public void ClickContinue() => Click(_continueButton);

    public void ClickCancel() => Click(_cancelButton);

    public void SubmitForm(string firstName, string lastName, string postalCode)
    {
        FillForm(firstName, lastName, postalCode);
        ClickContinue();
    }

    public string GetErrorMessage() => GetText(_errorBanner);

    public bool IsErrorDisplayed() => IsVisible(_errorBanner);
}
