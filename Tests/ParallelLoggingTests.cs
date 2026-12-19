using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using SauceDemo.Exam.De06.Pages;

namespace SauceDemo.Exam.De06.Tests;

[TestFixture]
public class ParallelLoginValidTests : BaseTest
{
    [Test]
    public void ValidLogin_NavigatesToInventory_WithProgressLogging()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);

        LogStep($"Navigating to {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);

        LogStep("Submitting valid credentials for standard_user");
        loginPage.Login("standard_user", "secret_sauce");

        LogStep("Waiting for navigation to inventory.html");
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
        var navigated = wait.Until(d => d.Url.Contains("inventory.html", StringComparison.OrdinalIgnoreCase));

        LogStep($"Navigation completed. Current URL: {Driver.Url}");
        Assert.Multiple(() =>
        {
            Assert.That(navigated, Is.True);
            Assert.That(Driver.Url, Does.Contain("inventory.html"));
        });
    }
}

[TestFixture]
public class ParallelLoginValidationTests : BaseTest
{
    [Test]
    public void EmptyCredentials_ShowsRequiredError_WithProgressLogging()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);

        LogStep($"Navigating to {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);

        LogStep("Submitting empty username and password");
        loginPage.Login(string.Empty, string.Empty);

        var errorMessage = loginPage.GetErrorMessage();
        LogStep($"Captured validation error: {errorMessage}");

        Assert.That(errorMessage, Does.Contain("Username is required"));
    }

    [Test, Explicit("Chạy thủ công để kiểm chứng tự động chụp ảnh màn hình vào screenshots/ khi test FAIL")]
    public void DemoAutoScreenshotOnFailure_Explicit()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);

        LogStep($"Navigating to {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);

        LogStep("Submitting empty username and password (intentional failure demo)");
        loginPage.Login(string.Empty, string.Empty);

        var errorMessage = loginPage.GetErrorMessage();
        LogStep($"Captured validation error: {errorMessage}");

        Assert.That(errorMessage, Does.Contain("INTENTIONAL_MISMATCH_FOR_SCREENSHOT_DEMO"));
    }
}
