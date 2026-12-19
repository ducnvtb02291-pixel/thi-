using System.Diagnostics;
using System.Text.RegularExpressions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De06.Config;

namespace SauceDemo.Exam.De06.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc và tiến trình từng test bằng TestContext.Progress & TestContext.Out.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL và đính kèm vào báo cáo .trx.
/// </summary>
public abstract class BaseTest
{
    private static readonly object DriverInitLock = new();
    private Stopwatch _testStopwatch = null!;

    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        _testStopwatch = Stopwatch.StartNew();
        Settings = TestSettings.Load();

        LogStep($"[START] Browser={Settings.Browser} | Headless={Settings.Headless} | WindowSize={Settings.WindowSize} | BaseUrl={Settings.BaseUrl}");

        var options = new ChromeOptions();

        if (!Settings.Browser.Equals("Chrome", StringComparison.OrdinalIgnoreCase))
        {
            throw new NUnit.Framework.AssertionException(
                $"Unsupported Browser '{Settings.Browser}'. This suite currently supports Chrome.");
        }

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--incognito");
        options.AddArgument("--disable-gpu");
        options.AddArgument("--disable-extensions");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-popup-blocking");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);

        // Tránh race condition của Selenium Manager khi nhiều worker cùng khởi tạo ChromeDriver lần đầu trên CI
        lock (DriverInitLock)
        {
            Driver = new ChromeDriver(options);
        }
        LogStep("ChromeDriver initialized successfully.");
    }

    [TearDown]
    public void BaseTearDown()
    {
        try
        {
            _testStopwatch?.Stop();
            var outcome = TestContext.CurrentContext.Result.Outcome.Status;
            var durationMs = _testStopwatch?.ElapsedMilliseconds ?? 0;

            LogStep($"[END] Status={outcome} | Duration={durationMs}ms");

            if (outcome == TestStatus.Failed)
            {
                var failureMessage = TestContext.CurrentContext.Result.Message;
                if (!string.IsNullOrWhiteSpace(failureMessage))
                {
                    LogStep($"[FAILURE] {failureMessage.Trim()}");
                }

                var screenshotPath = CaptureScreenshot("FAIL");
                if (screenshotPath != null)
                {
                    TestContext.AddTestAttachment(
                        screenshotPath,
                        $"Failure screenshot for {TestContext.CurrentContext.Test.Name}");
                    LogStep($"[SCREENSHOT] Saved failure screenshot: {screenshotPath}");
                }
            }
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    /// <summary>
    /// Ghi log tiến trình có timestamp, WorkerId, ThreadId và tên test.
    /// Xuất đồng thời ra TestContext.Progress (console real-time) và TestContext.Out (lưu vào file .trx).
    /// </summary>
    protected void LogStep(string message)
    {
        var workerId = TestContext.CurrentContext.WorkerId ?? "main";
        var threadId = Environment.CurrentManagedThreadId;
        var testName = TestContext.CurrentContext.Test.Name;
        var line = $"[{DateTime.Now:HH:mm:ss.fff}] [Worker:{workerId}|T{threadId}] [{testName}] {message}";

        TestContext.Progress.WriteLine(line);
        TestContext.Out.WriteLine(line);
    }

    /// <summary>
    /// Chụp ảnh màn hình trình duyệt hiện tại và lưu vào thư mục screenshots/ ở gốc project.
    /// </summary>
    protected string? CaptureScreenshot(string? prefix = null)
    {
        if (Driver is not ITakesScreenshot screenshotDriver)
        {
            LogStep("[WARN] Current driver does not support ITakesScreenshot; skipping screenshot.");
            return null;
        }

        try
        {
            var screenshotsDir = ResolveScreenshotsDirectory();
            Directory.CreateDirectory(screenshotsDir);

            var sanitizedTestName = SanitizeFileName(TestContext.CurrentContext.Test.Name);
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
            var fileName = string.IsNullOrWhiteSpace(prefix)
                ? $"{sanitizedTestName}_{timestamp}.png"
                : $"{SanitizeFileName(prefix)}_{sanitizedTestName}_{timestamp}.png";

            var filePath = Path.Combine(screenshotsDir, fileName);
            screenshotDriver.GetScreenshot().SaveAsFile(filePath);
            return filePath;
        }
        catch (Exception ex)
        {
            LogStep($"[WARN] Failed to capture screenshot: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Tìm thư mục gốc chứa file .csproj để luôn lưu ảnh vào SauceDemo.Exam.De06/screenshots/.
    /// </summary>
    public static string ResolveScreenshotsDirectory()
    {
        var currentDir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (currentDir != null)
        {
            if (currentDir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(currentDir.FullName, "screenshots");
            }

            currentDir = currentDir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.TestDirectory, "screenshots");
    }

    /// <summary>
    /// Chuẩn hóa chuỗi thành tên file an toàn (xử lý tên test có ký tự đặc biệt hoặc quá dài).
    /// </summary>
    public static string SanitizeFileName(string rawName, int maxLength = 80)
    {
        if (string.IsNullOrWhiteSpace(rawName))
        {
            return "test";
        }

        var invalidChars = Path.GetInvalidFileNameChars()
            .Concat(new[] { ' ', '"', '\'', '(', ')', ',', ';', ':', '[', ']' })
            .ToHashSet();

        var cleanedChars = rawName
            .Select(ch => invalidChars.Contains(ch) ? '_' : ch)
            .ToArray();

        var collapsed = Regex.Replace(new string(cleanedChars), "_+", "_").Trim('_');

        if (collapsed.Length > maxLength)
        {
            collapsed = collapsed[..maxLength].TrimEnd('_');
        }

        return string.IsNullOrEmpty(collapsed) ? "test" : collapsed;
    }
}
