using NUnit.Framework;
using SauceDemo.Exam.De06.Pages;

namespace SauceDemo.Exam.De06.Tests;

/// <summary>
/// Bộ kiểm thử tự động hóa cho Form Checkout Step 1 (sau khi tái cấu trúc từ Legacy Code).
/// Sử dụng Page Object Model (POM) và chờ tường minh (WebDriverWait), không dùng Thread.Sleep hay locator trực tiếp.
/// </summary>
[TestFixture]
public class LegacyCheckoutValidationTests : BaseTest
{
    private LoginPage _loginPage = null!;
    private InventoryPage _inventoryPage = null!;
    private CartPage _cartPage = null!;
    private CheckoutStepOnePage _checkoutStepOnePage = null!;
    private CheckoutStepTwoPage _checkoutStepTwoPage = null!;

    [SetUp]
    public void NavigateToCheckoutStepOne()
    {
        _loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        _inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        _cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        _checkoutStepOnePage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);
        _checkoutStepTwoPage = new CheckoutStepTwoPage(Driver, Settings.TimeoutSeconds);

        _loginPage.Open(Settings.BaseUrl);
        _loginPage.Login("standard_user", "secret_sauce");

        Assert.That(_inventoryPage.IsLoaded(), Is.True, "Trang Inventory phải được tải sau khi đăng nhập.");
        _inventoryPage.AddBackpackToCart();
        _inventoryPage.GoToCart();

        Assert.That(_cartPage.IsLoaded(), Is.True, "Trang Cart phải được tải.");
        _cartPage.ClickCheckout();

        Assert.That(_checkoutStepOnePage.IsLoaded(), Is.True, "Trang Checkout Step 1 phải được tải.");
    }

    [Test]
    public void EmptyAllFields_ShouldDisplayFirstNameRequiredError()
    {
        _checkoutStepOnePage.SubmitForm(string.Empty, string.Empty, string.Empty);

        Assert.That(_checkoutStepOnePage.GetErrorMessage(), Is.EqualTo("Error: First Name is required"));
    }

    [Test]
    public void MissingLastName_ShouldDisplayLastNameRequiredError()
    {
        _checkoutStepOnePage.SubmitForm("Nguyen", string.Empty, string.Empty);

        Assert.That(_checkoutStepOnePage.GetErrorMessage(), Is.EqualTo("Error: Last Name is required"));
    }

    [Test]
    public void MissingPostalCode_ShouldDisplayPostalCodeRequiredError()
    {
        _checkoutStepOnePage.SubmitForm("Nguyen", "An", string.Empty);

        Assert.That(_checkoutStepOnePage.GetErrorMessage(), Is.EqualTo("Error: Postal Code is required"));
    }

    [TestCase("Nguyen", "Van An", "700000", TestName = "ValidStandardInput_ShouldNavigateToStepTwo")]
    [TestCase("A", "B", "1", TestName = "BoundarySingleCharacter_ShouldNavigateToStepTwo")]
    [TestCase("Special!@#", "User$%^&*()", "700-00/VN", TestName = "BoundarySpecialCharacters_ShouldNavigateToStepTwo")]
    public void ValidAndBoundaryInputs_ShouldNavigateToCheckoutStepTwo(string firstName, string lastName, string postalCode)
    {
        _checkoutStepOnePage.SubmitForm(firstName, lastName, postalCode);

        Assert.That(_checkoutStepTwoPage.IsLoaded(), Is.True, "Phải chuyển sang trang checkout-step-two.html.");
        Assert.That(_checkoutStepTwoPage.GetCurrentUrl(), Does.Contain("checkout-step-two.html"));
    }

    [Test]
    public void Boundary100Characters_ShouldNavigateToCheckoutStepTwo()
    {
        var longFirstName = new string('A', 100);
        var longLastName = new string('B', 100);
        var longPostalCode = new string('9', 100);

        _checkoutStepOnePage.SubmitForm(longFirstName, longLastName, longPostalCode);

        Assert.That(_checkoutStepTwoPage.IsLoaded(), Is.True, "Phải chuyển sang trang checkout-step-two.html với chuỗi biên 100 ký tự.");
        Assert.That(_checkoutStepTwoPage.GetCurrentUrl(), Does.Contain("checkout-step-two.html"));
    }

    [Test]
    public void ClickCancel_ShouldReturnToCartAndPreserveItems()
    {
        _checkoutStepOnePage.ClickCancel();

        Assert.That(_cartPage.IsLoaded(), Is.True, "Bấm Cancel phải quay lại /cart.html.");
        Assert.That(_cartPage.GetCurrentUrl(), Does.Contain("/cart.html"));
        Assert.That(_cartPage.GetItemCount(), Is.EqualTo(1), "Sản phẩm trong giỏ hàng phải được giữ nguyên.");
        Assert.That(_cartPage.GetItemNames(), Does.Contain("Sauce Labs Backpack"));
    }
}
