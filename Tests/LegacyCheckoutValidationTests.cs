using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Exam.De06.Tests;

// [LEGACY CODE - CẦN TÁI CẤU TRÚC]
public class LegacyCheckoutValidationTests
{
    private IWebDriver _driver = null!;

    [SetUp]
    public void Setup()
    {
        _driver = new ChromeDriver();
    }

    [Test]
    public void EmptyFirstName_Legacy()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        _driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
        _driver.FindElement(By.Id("login-button")).Click();
        Thread.Sleep(1500);

        _driver.FindElement(By.Id("add-to-cart-sauce-labs-backpack")).Click();
        _driver.FindElement(By.ClassName("shopping_cart_link")).Click();
        _driver.FindElement(By.Id("checkout")).Click();
        Thread.Sleep(1000);

        _driver.FindElement(By.Id("continue")).Click();
        Thread.Sleep(1000);
        var err = _driver.FindElement(By.XPath("//h3[@data-test='error']")).Text;
        Assert.That(err, Does.Contain("First Name is required"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
