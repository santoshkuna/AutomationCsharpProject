
using MB.Co.UIRegressionTestSuite.Models.TestModels;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OpenQA.Selenium;
using System.Reflection;

namespace MB.Co.UIRegressionTestSuite.TestEnvironment
{
    public class TestExecutionFixture
    {
        public static readonly IWebDriver webDriver;
        public static string Environment { get; private set; }
        public static string Market { get; private set; }
        public static string ProductStream { get; private set; }
        public static string BaseUrl { get; private set; }
        public static IConfiguration? Configuration { get; private set; }
        public static List<DynamicItems> TestData { get; private set; }
        public static string UploadFiles { get; private set; }
        public static string DownloadFiles { get; private set; }


        static TestExecutionFixture()
        {
            Environment = "Integration";
            Market = "557";
            ProductStream = "PC";
            var configBuilder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment}.json", optional: true, reloadOnChange: true);
            //.AddUserSecrets<TestExecutionFixture>(optional: false);
            Configuration = configBuilder.Build();
            BaseUrl = AppSettings.Get(Configuration, "BaseUrl");
            TestData = GetTestData<DynamicItems>(Market, ProductStream, Environment);
            UploadFiles = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, Path.Combine("UploadFiles", ProductStream, Market));
            DownloadFiles = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "DownloadedFiles", ProductStream, Market);
        }

        /// <summary>
        /// Get environment/Market/product stream specific data
        /// </summary>
        /// <returns></returns>
        public static List<T> GetTestData<T>(string market, string stream, string environment)
        {
            var jsonData = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "DataSource", "DynamicData.json")));
            var data = JsonConvert.DeserializeObject<List<T>>(jsonData);
            var marketProp = typeof(T).GetProperty("MarketId", BindingFlags.Public | BindingFlags.Instance);
            var streamProp = typeof(T).GetProperty("ProductStream", BindingFlags.Public | BindingFlags.Instance);
            var environmentProp = typeof(T).GetProperty("Environment", BindingFlags.Public | BindingFlags.Instance);

            if (marketProp == null || streamProp == null || environmentProp == null)
            {
                throw new InvalidOperationException("The type T must have Market, Stream, and Environment properties.");
            }

            return data.Where(x =>
                 ((string)marketProp.GetValue(x, null) == null || (string)marketProp.GetValue(x, null) == market) &&
                 (string)streamProp.GetValue(x, null) == stream &&
                 ((string)environmentProp.GetValue(x, null) == null || (string)environmentProp.GetValue(x, null) == environment)
             ).ToList();
        }
    }
}