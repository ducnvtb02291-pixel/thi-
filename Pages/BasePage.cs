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

    protected bool WaitUrlContains(string urlPart)
    {
        return Wait.Until(d => d.Url.Contains(urlPart, StringComparison.OrdinalIgnoreCase));
    }

    protected bool WaitInvisible(By locator)
    {
        return Wait.Until(d =>
        {
            var els = d.FindElements(locator);
            return els.Count == 0 || !els[0].Displayed;
        });
    }

    protected bool IsVisible(By locator)
    {
        try
        {
            var els = Driver.FindElements(locator);
            return els.Count > 0 && els[0].Displayed;
        }
        catch (Exception ex) when (ex is NoSuchElementException or StaleElementReferenceException)
        {
            return false;
        }
    }

    protected void SelectByValue(By locator, string value)
    {
        var select = new SelectElement(WaitVisible(locator));
        select.SelectByValue(value);
    }

    protected IReadOnlyCollection<IWebElement> FindElements(By locator) => Driver.FindElements(locator);

    public string GetCurrentUrl() => Driver.Url;
}
