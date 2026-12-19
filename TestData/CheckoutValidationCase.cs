using System.Text.Json;
using NUnit.Framework;

namespace SauceDemo.Exam.De06.TestData;

public sealed class CheckoutValidationCase
{
    public string CaseName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public bool ExpectedValid { get; set; }
    public string ExpectedError { get; set; } = "";

    public static IEnumerable<TestCaseData> LoadCases()
    {
        var dataPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "TestData",
            "checkout_validation_cases.json");

        if (!File.Exists(dataPath))
        {
            throw new FileNotFoundException(
                "Khong tim thay file du lieu checkout_validation_cases.json.",
                dataPath);
        }

        var json = File.ReadAllText(dataPath);
        var cases = JsonSerializer.Deserialize<List<CheckoutValidationCase>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (cases is null || cases.Count < 7)
        {
            throw new InvalidDataException(
                "checkout_validation_cases.json phai chua it nhat 7 test case.");
        }

        foreach (var caseData in cases)
        {
            yield return new TestCaseData(caseData)
                .SetName($"Checkout_{caseData.CaseName}");
        }
    }
}
