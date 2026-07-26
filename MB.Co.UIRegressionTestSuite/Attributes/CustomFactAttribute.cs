using MB.Co.UIRegressionTestSuite.TestEnvironment;
using Xunit;
using Xunit.Sdk;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
[XunitTestCaseDiscoverer("MB.Co.UIRegressionTestSuite.Attributes.RetryTestCaseDiscoverer", "MB.Co.UIRegressionTestSuite")]
public class CustomFactAttribute : FactAttribute
{
    public int MaxRetries { get; set; } = 3;

    public CustomFactAttribute(string? productStream = null, int maxRetries = 2, bool skip = false)
    {
        MaxRetries = maxRetries;
        if (!string.IsNullOrEmpty(productStream) && TestExecutionFixture.ProductStream.ToLower() != productStream.ToLower())
        {
            Skip = $"Test skipped on product stream: {TestExecutionFixture.ProductStream}";
        }

        if (skip == true)
            Skip = $"Test skipped";
    }
}