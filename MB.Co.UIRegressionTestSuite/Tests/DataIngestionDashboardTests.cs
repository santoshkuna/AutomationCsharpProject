using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestSuite.Pages;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using MB.Co.UIRegressionTestSuite.Utils;
using Newtonsoft.Json;
using OpenQA.Selenium;
using System.Globalization;
using Xunit;
using Xunit.Abstractions;

namespace MB.Co.UIRegressionTestSuite.Tests
{
    [CollectionDefinition("RegressionTestSuitCollection", DisableParallelization = true)]
    public class DataIngestionDashboardTests : DataIngestionDashboardPage
    {
        public DataIngestionDashboardTests(ITestOutputHelper outputMsg) : base(outputMsg)
        {
        }


        [CustomFact]
        public async void DataIngestionTimeStamp()
        {
            var apiResponse = await GetSourceDataFromAPI();
            var uiResponse = GetSourceDataFromUI();

            Assert.Equal(apiResponse.Count, uiResponse.Count);
            for (int i = 0; i < apiResponse.Count; i++)
            {
                Assert.Equivalent(apiResponse[i], uiResponse[i]);
            }
        }
    }
}