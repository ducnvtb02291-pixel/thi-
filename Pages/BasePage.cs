using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De06.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Y4).
/// Nhiệm vụ nhóm: hoàn thiện các hàm chờ tường minh (WebDriverWait) dùng chung
/// để KHÔNG còn bất kỳ lệnh Thread.Sleep nào trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException),
            typeof(ElementClickInterceptedException));
    }

    protected IWebElement WaitExists(By locator)
    {
        return Wait.Until(d => d.FindElement(locator));
    }

    protected IReadOnlyCollection<IWebElement> WaitAllVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var els = d.FindElements(locator);
            return els.Count > 0 && els.All(e => e.Displayed) ? els : null!;
        });
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected void Click(By locator)
    {
        Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            if (!el.Displayed || !el.Enabled)
            {
                return false;
            }

            ((IJavaScriptExecutor)d).ExecuteScript("arguments[0].scrollIntoView({block: 'center'});", el);
            el.Click();
            return true;
        });
    }

    protected void Type(By locator, string text)
    {
        Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            if (!el.Displayed || !el.Enabled)
            {
                return false;
            }

            el.Clear();
            if (!string.IsNullOrEmpty(text))
            {
                el.SendKeys(text);
            }

            return true;
        });
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    // TODO (Nhóm mở rộng): bổ sung WaitInvisible, WaitUrlContains, SelectByValue... nếu cần.
}
