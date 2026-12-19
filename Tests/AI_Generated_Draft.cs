using NUnit.Framework;
using OpenQA.Selenium;

namespace SauceDemo.Exam.De06.Tests;

// [AI GENERATED DRAFT - CẦN THẨM ĐỊNH & BẮT LỖI AI (Y7)]
public class AI_Generated_CheckoutValidationDraft
{
    public void ValidateForm_AIDraft(IWebDriver driver)
    {
        // AI lỗi 1: Bịa locator #zip-code (thực tế: #postal-code / [data-test='postalCode'])
        driver.FindElement(By.Id("zip-code")).SendKeys("");
        driver.FindElement(By.Id("continue")).Click();
        Thread.Sleep(1000); // AI lỗi 2: Thread.Sleep

        var err = driver.FindElement(By.CssSelector("[data-test='error']")).Text;
        // AI lỗi 3: Assert sai thứ tự ưu tiên lỗi (khi tất cả rỗng, lỗi đầu tiên là First Name is required)
        Assert.That(err, Does.Contain("Postal Code is required"));
    }
}
