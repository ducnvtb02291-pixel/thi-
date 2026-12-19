using NUnit.Framework;
using SauceDemo.Exam.De06.Pages;
using SauceDemo.Exam.De06.TestData;

namespace SauceDemo.Exam.De06.Tests;

[Parallelizable(ParallelScope.Fixtures)]
[Category("Cau3-DataDriven")]
public class CheckoutValidationDataDrivenTests : BaseTest
{
    [TestCaseSource(typeof(CheckoutValidationCase), nameof(CheckoutValidationCase.LoadCases))]
    public void CheckoutValidation_DataDriven(CheckoutValidationCase caseData)
    {
        var login = new LoginPage(Driver, Settings.TimeoutSeconds);
        login.Open(Settings.BaseUrl);
        login.Login("standard_user", "secret_sauce");

        var inventory = new InventoryPage(Driver, Settings.TimeoutSeconds);
        Assert.That(inventory.IsLoaded(), Is.True, "Trang Inventory phải được tải sau khi đăng nhập.");
        inventory.AddBackpackToCart();
        inventory.OpenCart();

        var cart = new CartPage(Driver, Settings.TimeoutSeconds);
        Assert.That(cart.IsLoaded(), Is.True, "Trang Cart phải được tải trước khi bấm Checkout.");
        cart.Checkout();

        var checkout = new CheckoutPage(Driver, Settings.TimeoutSeconds);
        checkout.EnterInformation(
            caseData.FirstName,
            caseData.LastName,
            caseData.PostalCode);
        checkout.Continue();

        if (caseData.ExpectedValid)
        {
            Assert.That(
                checkout.IsOnOverviewPage(),
                Is.True,
                $"Case '{caseData.CaseName}' should navigate to checkout-step-two.html.");
        }
        else
        {
            Assert.That(
                checkout.GetErrorMessage(),
                Does.Contain(caseData.ExpectedError),
                $"Case '{caseData.CaseName}' returned an unexpected error.");
        }
    }
}
