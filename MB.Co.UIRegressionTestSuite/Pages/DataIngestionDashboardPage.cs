using MB.Co.UIRegressionTestSuite.Constants;
using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using MB.Co.UIRegressionTestSuite.Tests;
using MB.Co.UIRegressionTestSuite.Utils;
using Newtonsoft.Json;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace MB.Co.UIRegressionTestSuite.Pages
{
    public class DataIngestionDashboardPage : SharedPageComponents
    {
        public readonly IWebDriver webDriver = Fixtures.WebDriverFixture.Instance;
        public DataIngestionDashboardPage(ITestOutputHelper outputMsg) : base(outputMsg) { }
        public void ClickTab(string tabName)
        {
            webDriver.WaitElement(By.XPath($"(//wb-tab[contains(text(),'{tabName}')])"));
            webDriver.Click(By.XPath($"(//wb-tab[contains(text(),'{tabName}')])"));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public static DataIngestionService[] ReadMetaData()
        {
            var jsonData = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "DataSource", "DataIngestionDashboard.json")));

            var dataIngestionDatas = JsonConvert.DeserializeObject<List<DataIngestionServiceMetaData>>(jsonData);

            var dataIngestionData = dataIngestionDatas.Find(x => x.ProductStream.ToString() == TestExecutionFixture.ProductStream && x.Market.Contains(TestExecutionFixture.Market));

            return dataIngestionData.Services;
        }

        public async Task<List<DataIngestionService>> GetSourceDataFromAPI()
        {
            var dataIngestionServices = ReadMetaData().ToList();

            for (var i = 0; i < dataIngestionServices.Count; i++)
            {
                var service = dataIngestionServices[i];

                var url = ApiEndpoints.DataIngestion.Replace("{market}", TestExecutionFixture.Market).Replace("{path}", service.Endpoint);
                var dataIngestionResponse = await ApiClient.ReadApiAsync<List<DataIngestionResponse>>(url, service.ServiceName);
                dataIngestionResponse = dataIngestionResponse.OrderByDescending(x => x.IngestionTimeStamp).ToList();

                for (var j = 0; j < service.Sources.Length; j++)
                {
                    var source = service.Sources[j];
                    var successfullData = dataIngestionResponse
                      .FindAll(x => x.Source == source.Name)
                      .FindAll(x => x.Status == true);
                    if (successfullData.Count > 0)
                    {
                        dataIngestionServices[i].Sources[j].LastSuccessfulDate = successfullData[0].IngestionTimeStamp.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }

                    var failedData = dataIngestionResponse
                      .FindAll(x => x.Source == source.Name)
                      .FindAll(x => x.Status == false);
                    if (failedData.Count > 0)
                    {
                        dataIngestionServices[i].Sources[j].LastFailedDate = failedData[0].IngestionTimeStamp.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }

                    DataIngestionResponse lastPlanned = null;
                    if (source.LastSuccessfulDate != "-" && source.LastFailedDate != "-")
                    {
                        lastPlanned = DateTime.ParseExact(source.LastSuccessfulDate, "dd/MM/yyyy", null).CompareTo(DateTime.ParseExact(source.LastFailedDate, "dd/MM/yyyy", null)) > 0 ? successfullData[0] : failedData[0];
                    }
                    if (source.LastSuccessfulDate == "-" && source.LastFailedDate != "-")
                    {
                        lastPlanned = failedData[0];
                    }
                    if (source.LastSuccessfulDate != "-" && source.LastFailedDate == "-")
                    {
                        lastPlanned = successfullData[0];
                    }

                    if (lastPlanned != null)
                    {
                        DateTime? nextDate = lastPlanned.IngestionTimeStamp;
                        switch (lastPlanned.Frequency)
                        {
                            case "Daily":
                                nextDate = nextDate?.AddDays(1);
                                break;
                            case "Weekly":
                                nextDate = nextDate?.AddDays(7);
                                break;
                            case "Monthly":
                                nextDate = nextDate?.AddMonths(1);
                                break;
                            case "Yearly":
                                nextDate = nextDate?.AddYears(1);
                                break;
                            default:
                                nextDate = null;
                                break;
                        }
                        if (nextDate != null)
                        {
                            dataIngestionServices[i].Sources[j].NextPlannedDate = nextDate?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                        }
                    }
                }
            }

            return dataIngestionServices;
        }

        public List<DataIngestionService> GetSourceDataFromUI()
        {
            var dataIngestionServices = ReadMetaData().ToList();
            NavigateToMenuScreens("Tools and Settings", "Data Ingestion Dashboard");
            var tabSizeQuery = "return document.querySelectorAll('wb-tab').length";
            var tabSize = int.Parse(((IJavaScriptExecutor)webDriver).ExecuteScript(tabSizeQuery).ToString());

            for (var i = 0; i < dataIngestionServices.Count; i++)
            {
                var service = dataIngestionServices[i];
                if (i != 0)
                {
                    ClickTab(service.DisplayName);
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
                var sourceSize = int.Parse(((IJavaScriptExecutor)webDriver).ExecuteScript("return document.querySelectorAll('.generic-card-list__card').length").ToString());
                for (var j = 0; j < sourceSize / tabSize; j++)
                {
                    var successulDateQuery = "return document.querySelectorAll('.generic-card-list__card')[" + j + "].querySelectorAll('.generic-card-list__card__info')[1].querySelectorAll('.body wb-text')[0].textContent";
                    var failedDateQuery = "return document.querySelectorAll('.generic-card-list__card')[" + j + "].querySelectorAll('.generic-card-list__card__info')[2].querySelectorAll('.body wb-text')[0].textContent";
                    var lastPlannedDateQuery = "return document.querySelectorAll('.generic-card-list__card')[" + j + "].querySelectorAll('.generic-card-list__card__info')[3].querySelectorAll('.body wb-text')[0].textContent";

                    dataIngestionServices[i].Sources[j].LastSuccessfulDate = ((IJavaScriptExecutor)webDriver).ExecuteScript(successulDateQuery).ToString();
                    dataIngestionServices[i].Sources[j].LastFailedDate = ((IJavaScriptExecutor)webDriver).ExecuteScript(failedDateQuery).ToString();
                    dataIngestionServices[i].Sources[j].NextPlannedDate = ((IJavaScriptExecutor)webDriver).ExecuteScript(lastPlannedDateQuery).ToString();
                }
            }

            return dataIngestionServices;
        }

    }
}