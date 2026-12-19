using NUnit.Framework;
using SauceDemo.Exam.De06.Pages;

namespace SauceDemo.Exam.De06.Tests;

// [AI GENERATED DRAFT - ĐÃ THẨM ĐỊNH & SỬA CHUẨN POM (CÂU 5)]
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_CheckoutValidationDraft : BaseTest
{
    [Test]
    public void ValidateEmptyForm_ShouldRequireFirstNameFirst()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("standard_user", "secret_sauce");

        var checkoutPage = new CheckoutStepOnePage(Driver, Settings.TimeoutSeconds);
        checkoutPage.Open(Settings.BaseUrl);
        checkoutPage.FillForm("", "", "");
        checkoutPage.ClickContinue();

        var err = checkoutPage.GetErrorMessage();
        Assert.That(err, Does.Contain("First Name is required"));
    }
}
