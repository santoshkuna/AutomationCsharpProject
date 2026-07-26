using OpenQA.Selenium.Interactions;
using OpenQA.Selenium;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using MB.Co.UIRegressionTestSuite.Utils;
using OpenQA.Selenium.Support.UI;
using MB.Co.UIRegressionTestSuite.Constants;
using Xunit.Abstractions;
using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestSuite.Fixtures;
using DocumentFormat.OpenXml.Bibliography;
using System.Xml.Linq;
using MB.Co.UIRegressionTestSuite.Tests;
using DocumentFormat.OpenXml.VariantTypes;
using MB.Co.UIRegressionTestUtilities.Helpers;
using MB.Co.UIRegressionTestUtilities.Models;
using MB.Co.UIRegressionTestSuite.Models.OrderScheduler;
using System.Collections.Generic;
using MB.Co.UIRegressionTestSuite.Models.ConfiguratorDashboard;
using System.ComponentModel.DataAnnotations;
using static MB.Co.UIRegressionTestSuite.Models.ConfiguratorDashboard.ConfigsSuggestionsDtoPc;
using static MB.Co.UIRegressionTestSuite.Models.ConfiguratorDashboard.OrdersConsideredDtoPc;
using MB.Co.UIRegressionTestUtilities.Models.Common;
using Xunit;

namespace MB.Co.UIRegressionTestSuite.Pages
{
    public class ConfiguratorDashboardPage : SharedPageComponents
    {
        public ConfiguratorDashboardPage(ITestOutputHelper outputMsg) : base(outputMsg)
        {
        }

        public string SubLinkNavigation(string code)
        {
            long RunID = 0;
            switch (code)
            {
                case "Vehicle Configurator":
                    ClickOnConfigurator(code);
                    break;
                case "Distribution Calculator":
                    ClickOnConfigurator(code);
                    break;
                case "Orders Considered":
                    RunID = ClickOnRunID();
                    ClickOnOrder(code);
                    break;
                case "Configurations Suggestions":
                    RunID = ClickOnRunID();
                    break;
                default:
                    RunID = ClickOnRunID();
                    break;
            }
            string runID = Convert.ToString(RunID);
            return runID;
        }
        public void ClickOnConfigurator(string code)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.WaitElementEnable(By.XPath("//wb-select"));
            webDriver.MoveToElement(By.XPath("//wb-select"));
            webDriver.MoveToElement(By.XPath($"//wb-tab/wb-text[contains(text(), '{code}')]"));
            webDriver.ExecuteJSScript("arguments[0].click()", webDriver.FindElement(By.XPath($"//wb-tab/wb-text[contains(text(), '{code}')]")));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public void ClearAllFilter()
        {
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            if (webDriver.IsDisplayed(By.XPath("//wb-tag[.='Clear All']")))
                webDriver.FindElement((By.XPath("//wb-tag[.='Clear All']"))).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public long ClickOnRunID()
        {
            if (webDriver.IsDisplayed(By.XPath("//wb-tag[.='Clear All']")))
                webDriver.FindElement((By.XPath("//wb-tag[.='Clear All']"))).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            webDriver.WaitElement(By.XPath("(//wb-select[@class='wb-select hydrated']//select[contains(@id,'select')])[1]"));
            var rowsPerPage = webDriver.FindElement(By.XPath("(//wb-select[@class='wb-select hydrated']//select[contains(@id,'select')])[1]"));
            var selectElement = new SelectElement(rowsPerPage);
            selectElement.SelectByText("Finished");
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            long RunId = Int64.Parse(webDriver.ExecuteJSScript($@"return  document.querySelector('wb-link')").Text);
            webDriver.ExecuteJSScript($@"return  document.querySelector('wb-link')").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return RunId;
        }
        public void ClickOnOrder(string code)
        {
            webDriver.ExecuteJSScript("window.scrollBy(0,-800)", null);
            webDriver.IsDisplayed(By.XPath($"//*[contains(@id,'{code}')]"));
            webDriver.ExecuteJSScript("arguments[0].click()", webDriver.FindElement(By.XPath($"//wb-tab[contains(.,'{code}')]")));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public void SendTriggerDateKeys(string date)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.WaitElement(By.XPath("//app-date-picker"));
            webDriver.FindElement(By.XPath("//app-date-picker")).Click();
            Actions actions = new Actions(webDriver);
            actions.SendKeys(Keys.ArrowLeft).Build().Perform();
            actions.SendKeys(Keys.ArrowLeft).Build().Perform();
            actions.SendKeys(date).Perform();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public bool IsTriggerDateFilterColumn(string date)
        {
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            var table = webDriver.FindElement(By.Id("editorTable"));
            var rows = table.FindElements(By.TagName("wb-table-row"));
            var Column = rows.Skip(1)
                            .Select(row => row.FindElements(By.TagName("wb-table-cell"))[4])
                            .ToList();
            var col = Column.Select(e => e.Text).ToList();
            bool condition = col.All(str => date.Contains(str));
            return condition;
        }
        public void ClickVcRunId()
        {
            if (!IsElementPresent())
            {
                if (TestExecutionFixture.ProductStream.Equals("Vans"))
                {
                    webDriver.MoveToElement(By.XPath("//wb-heading"));
                    IWebElement statusDropDown = webDriver.FindElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[1]"));
                    SelectElement selector = new SelectElement(statusDropDown);
                    selector.SelectByText("Finished");
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
                webDriver.WaitElement(By.XPath("//wb-heading[@class='wb-heading hydrated']"));
                webDriver.WaitElementExists(By.XPath("//wb-table-row[2]"));
                webDriver.FindElement(By.XPath("//wb-link[1]")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
        }
        public bool codeShares()
        {
            webDriver.WaitElementExists(By.XPath("(//wb-link[@class='wb-link hydrated'])"));
            webDriver.FindElement(By.XPath("(//wb-link[@class='wb-link hydrated'])")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            var element = webDriver.FindElement(By.XPath("(//wb-accordion-item)[2]"));
            //((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            ((IJavaScriptExecutor)webDriver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);");
            webDriver.ScrollToElement(element);
            element.Click();
            return webDriver.FindElement(By.XPath("(//lib-config-code-list//wb-grid-col)[11]")).Displayed;
        }

        public bool NavigateToTab(string tab)
        {
            webDriver.WaitElement(By.XPath($"//wb-text[text() ='{tab}']"));
            IWebElement Subtab = webDriver.FindElement(By.XPath($"//wb-text[text() ='{tab}']"));
            webDriver.MoveToElement(By.XPath($"//wb-text[text() ='{tab}']"));
            Subtab.Click();
            return webDriver.FindElement(By.XPath($"//wb-text[text() ='{tab}']")).Displayed;
        }
        public void OutPutDropDownFilter()
        {
            int statusCounter = 1;
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            var dropDownElement = webDriver.SelectElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[2]"));
            List<string> selectOptions = dropDownElement.Options
              .Select(option => option.GetAttribute("value"))
              .ToList();

            for (int option = 1; option < selectOptions.Count; option++)
            {
                if (option == 1)
                {
                    if (TestExecutionFixture.ProductStream.Equals("PC"))
                    {
                        webDriver.FindElement(By.XPath($"//wb-table-header[9]/app-table-header/wb-list/wb-icon[@name = 'bds/caret-up-down/16']")).Click();
                    }
                    if (TestExecutionFixture.ProductStream.Equals("Vans"))
                    {
                        webDriver.FindElement(By.XPath($"//wb-table-header[7]/app-table-header/wb-list/wb-icon[@name = 'bds/caret-up-down/16']")).Click();
                    }
                }
                OutputDropDownHelperCore(option);
                int outPutValue = 0;
                if (TestExecutionFixture.ProductStream.Equals("Vans"))
                {
                    outPutValue = int.Parse(webDriver.FindElement(By.XPath("(//wb-table-row/wb-table-cell[7])[1]")).Text);
                }
                else
                {
                    outPutValue = int.Parse(webDriver.FindElement(By.XPath("(//wb-table-row/wb-table-cell[9])[1]")).Text);
                }
                {
                    if (option == 1 && outPutValue >= 10)
                    {
                        statusCounter++;
                    }
                    else if (option == 2 && outPutValue >= 50)
                    { statusCounter++; }
                    else if (option == 3 && outPutValue >= 100)
                    { statusCounter++; }
                    else if (option == 4 && outPutValue >= 250)
                    { statusCounter++; }
                }
            }
            Assert.True(statusCounter == selectOptions.Count);
        }
        public void OutputDropDownHelperCore(int selectedIndex)
        {
            // Applying Status Filter
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            var statusDropDown = webDriver.SelectElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[2]"));
            statusDropDown.SelectByIndex(selectedIndex);
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            datavalidation();
        }
        public void datavalidation()
        {
            if (IsEmpty() == true)
            {
                outputMsg.WriteLine("No data is available in the table");
                Assert.True(false);
                return;
            }
        }
        public List<string> RowsPerPage()
        {
            webDriver.WaitElementExists(By.XPath("//wb-table-row[2]"));
            var table = webDriver.FindElement(By.Id("editorTable"));
            var rows = webDriver.FindElements(By.TagName("wb-table-row"));
            var Column = rows.Skip(1)
                    .Select(row => row.FindElements(By.TagName("wb-table-cell"))[1])
                    .ToList();
            return Column.Select(e => e.Text).ToList();
        }
        public void NavigateVCDCTab(string tab)
        {
            webDriver.WaitElementEnable(By.XPath($"//wb-text[text() ='{tab}']"));
            webDriver.MoveToElement(By.XPath($"//wb-text[text() ='{tab}']"));
            IWebElement element = webDriver.FindElement(By.XPath($"//wb-text[text() ='{tab}']"));
            ((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView({ block: 'center', inline: 'center' });", element);
            webDriver.FindElement(By.XPath($"//wb-text[text() ='{tab}']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public string VC_DC_Export(string tab, int take)
        {
            string runId = ClickExportRun();

            for (int i = 1; i <= take; i++)
            {
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                var filename = webDriver.FindElement(By.XPath($"(//div[contains(@class,'downloadCenterCard')]//div[@class='fileName']/wb-text)[{i}]"));
                var fileDescription = webDriver.FindElement(By.XPath($"(//div[contains(@class,'downloadCenterCard')]//div[@class='fileDescriptions']/wb-text)[{i}]"));
                var readyText = webDriver.FindElement(By.XPath($"(//wb-text[@class = 'fileDescriptions__title wb-text hydrated'])[{i}]"));
                if (readyText.Text != "Ready to Download") { i = i - 1; continue; }

                Assert.True(filename.Text.Contains(runId));
                Assert.Contains(fileDescription.Text, tab == "DC" ? filename.Text.Contains("Orders")
                  ? "File preparation failed" : "Ready to Download" : "Ready to Download");
            }
            return runId;
        }

        public String ClickExportRun()
        {
            String textonScreen = null;
            if (!IsElementPresent())
            {
                if (TestExecutionFixture.ProductStream.Equals("Vans"))
                {
                    webDriver.MoveToElement(By.XPath("//wb-heading"));
                    IWebElement statusDropDown = webDriver.FindElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[1]"));
                    SelectElement selector = new SelectElement(statusDropDown);
                    selector.SelectByText("Finished");
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
                webDriver.WaitElement(By.XPath("(//wb-table-cell//wb-text//wb-link)[1]"));
                webDriver.MoveToElement(By.XPath("(//wb-table-cell//wb-text//wb-link)[1]"));
                webDriver.FindElement(By.XPath("//div[@class='editRowContainer__btn']")).Click();
                webDriver.FindElement(By.XPath("//generic-popup//wb-list-group")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                webDriver.WaitElement(By.XPath("//wb-modal//wb-text[@tag='div']"));
                textonScreen = webDriver.FindElement(By.XPath("//wb-modal//wb-text[@tag='div']")).Text;
                webDriver.FindElement(By.XPath("//wb-button[text() ='Download Center']")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
            return textonScreen.Substring(28, 10);
        }
        public Boolean IsElementPresent()
        {
            try
            {
                return webDriver.FindElement(By.XPath("//wb-heading[text()='No entries found']")).Displayed;
            }
            catch (Exception ex) { return false; }
        }

        public string NavigateConfigurationsSuggestions(int statusIndex)
        {
            // Apply Finished Filter
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            Actions actions = new Actions(webDriver);
            IWebElement statusDropDown = webDriver.FindElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[1]"));
            actions.MoveToElement(statusDropDown);
            actions.Perform();
            SelectElement selector = new SelectElement(statusDropDown);
            selector.SelectByIndex(statusIndex);
            //Click on ID
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var runId = webDriver.FindElement(By.XPath("//wb-table-row[2]/wb-table-cell[2]/wb-text/wb-link")).Text;
            //webDriver.ScrollToElement(webDriver.FindElement(By.XPath("//wb-table-row[2]/wb-table-cell[2]")));
            webDriver.FindElement(By.XPath("//wb-table-row[2]/wb-table-cell[2]/wb-text/wb-link")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return runId;
        }
        public string NavigateOrdersConsidered(int statusIndex)
        {
            var runId = NavigateConfigurationsSuggestions(statusIndex);
            //Click on Orders Considered Tab
            webDriver.FindElement(By.XPath("//wb-grid-row/div/wb-tabs/wb-tab[@name = 'orders']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return runId;
        }
        public List<String> StatusDropDownHelperCore(int statusIndex)
        {
            // Applying Status Filter
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            IWebElement statusDropDown = webDriver.FindElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[1]"));
            SelectElement selector = new SelectElement(statusDropDown);
            selector.SelectByIndex(statusIndex);
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            if (IsEmpty() == true)
                return [];

            // Applying 50 Rows Per Page Filter
            var drpDown = webDriver.FindElement(By.XPath("(//select[contains(@id,'')])[3]"));
            selector = new SelectElement(drpDown);
            selector.SelectByValue("50");
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            // Number of Pages
            int numOfPages = NumberofPages();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            // Data Extraction

            List<string> statusColumnDataPerPage = [];
            List<String> statusColumnData = [];
            for (int loop = 0; loop < numOfPages; loop++)
            {
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                statusColumnDataPerPage = ExtractColumnData("//wb-table-row/wb-table-cell[4]");
                statusColumnData.AddRange(statusColumnDataPerPage);
                PaginationHandler();
            }
            return statusColumnData;
        }
        public int NumberofPages()
        {
            // Helper Method to get the number of pages
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            string script = "return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button').length-1].textContent";
            string TotalPages = (string)((IJavaScriptExecutor)webDriver).ExecuteScript(script);
            int UI_totalpage = int.Parse(TotalPages);
            return UI_totalpage;
        }
        public void PaginationHandler()
        {
            webDriver.MoveToElement(By.XPath("//wb-grid-col[@id='pagination__middle']"));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.ExecuteJSScript($@"return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text').length-1]").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public int StatusDropDown()
        {
            List<int> countResults = [];
            int statusCounter = 0;
            for (int statusIndex = 1; statusIndex < 5; statusIndex++)
            {
                var result = StatusDropDownHelperCore(statusIndex);
                var uniqueStatus = new HashSet<String>(result);
                if (statusIndex == 1 && uniqueStatus.Count == 2)
                {
                    statusCounter = 1;
                }
                else if (uniqueStatus.Count == 0)
                    continue;
                else
                {
                    statusCounter = uniqueStatus.Count;
                }
                countResults.Add(statusCounter);
            }
            var uniqueStatusCount = new HashSet<int>(countResults);
            return uniqueStatusCount.Count;
        }
        public void VC_Sorting()
        {
            TestColumnSorting(Xpaths.pagesAsc, Xpaths.pagesDesc, 2, new List<int>());
        }
        public void DC_Sorting()
        {
            TestColumnSorting(Xpaths.pagesAsc, Xpaths.pagesDesc, 2, new List<int>());
        }
        public void VC_Filtering()
        {
            TestColumnFiltering(2, new List<int>() { 5, 8, 9 });
        }
        public void DC_Filtering()
        {
            TestColumnFiltering(2, new List<int>() { 5 });
        }
        public void VC_ConfigurationsSuggestions_Sorting()
        {
            NavigateConfigurationsSuggestions(3);
            TestColumnSorting(Xpaths.pagesAsc, Xpaths.pagesDesc, 1, new List<int>());
        }
        public void DC_ConfigurationsSuggestions_Sorting()
        {
            NavigateConfigurationsSuggestions(3);
            TestColumnSorting(Xpaths.pagesAsc, Xpaths.pagesDesc, 1, new List<int>() { 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 });
        }
        public void VC_ConfigurationsSuggestions_Filtering()
        {
            NavigateConfigurationsSuggestions(3);
            TestColumnFiltering(1, new List<int>() { 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 });
        }
        public void DC_ConfigurationsSuggestions_Filtering()
        {
            NavigateConfigurationsSuggestions(3);
            TestColumnFiltering(1, new List<int>());
        }

        public void VC_OrdersConsidered_Sorting()
        {
            NavigateOrdersConsidered(3);
            TestColumnSorting(Xpaths.pagesAsc, Xpaths.pagesDesc, 1, new List<int>() { 10, 11, 12 });
        }
        public void VC_OrdersConsidered_Filtering()
        {
            NavigateOrdersConsidered(3);
            TestColumnFiltering(1, new List<int>() { 10, 11, 12 });
        }

        public void ClickDcRunId()
        {
            if (TestExecutionFixture.ProductStream.Equals("Vans"))
            {
                webDriver.MoveToElement(By.XPath("//wb-heading"));
                IWebElement statusDropDown = webDriver.FindElement(By.XPath("(//app-filter//wb-select[@class='wb-select hydrated']//select)[1]"));
                SelectElement selector = new SelectElement(statusDropDown);
                selector.SelectByText("Finished");
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
            webDriver.WaitElement(By.XPath("//wb-heading[@class='wb-heading hydrated']"));
            webDriver.WaitElementExists(By.XPath("//wb-table-row[2]"));
            //webDriver.FindElement(By.XPath("(//wb-link)[1]")).Click();
            var element = webDriver.FindElement(By.XPath("(//wb-link)[1]"));
            //((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            var icon = webDriver.FindElement(By.XPath("//span[@class='word' and text()='Run']"));
            //((IJavaScriptExecutor)webDriver).ExecuteScript("window.scrollTo(0, document.body.scrollHeight);", icon);
            webDriver.ScrollToElement(icon);
            element.Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public void SearchandClickForFinishedStatus()
        {
            //santosh changes
            /*webDriver.WaitElement(By.XPath("(//wb-icon[@name='bds/search/24'])[5]"));
            webDriver.FindElement(By.XPath("(//wb-icon[@name='bds/search/24'])[5]")).Click();*/
            //santosh added 2lines
            webDriver.WaitElement(By.XPath("(//wb-icon[@name='bds/search/16'])"));
            webDriver.FindElement(By.XPath("(//wb-icon[@name='bds/search/16'])")).Click();
            webDriver.ExecuteJSScript("return document.querySelector('div.table-header__search wb-input').shadowRoot.querySelector('input')").SendKeys("Finished");
            webDriver.MoveToElement(By.XPath("(//wb-round-button)[2]"));
            webDriver.FindElement(By.XPath("(//wb-round-button)[2]")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public string ReadVariantFromGrid()
        {
            return webDriver.FindElement(By.XPath("//wb-table-row[2]/wb-table-cell[4]")).Text;
        }

        public DistributionCalculatorStockStandardDto StockStandardApiResponse(string variant)
        {
            var url = Endpoints.configStockStandardUrl.Replace("{marketId}", TestExecutionFixture.Market).Replace("{variantId}", variant);
            return ApiClient.ReadApiAsync<DistributionCalculatorStockStandardDto>(url, "Meta_stock").Result;
        }
        public List<StockStandardUiModal> StockStandardUiData()
        {
            var accordians = webDriver.FindElements(By.XPath($"//lib-accordion-rows"));
            var uiStockStandardList = new List<StockStandardUiModal>();
            for (int i = 1; i <= accordians.Count; i++)
            {
                var rows = webDriver.FindElements(By.XPath($"//lib-accordion-rows[{i}]/lib-table-row"));
                for (int j = 1; j <= rows.Count; j++)
                {
                    var cells = webDriver.FindElements(By.XPath($"//lib-accordion-rows[{i}]/lib-table-row[{j}]/tr/lib-table-cell/td/div/div/span"));
                    uiStockStandardList.Add(StockStandardUiModal.MapUiRows(cells));
                }
            }
            return uiStockStandardList;
        }
        public void CompareStockStandardData(string variant)
        {
            var apiResponseData = StockStandardApiResponse(variant);
            var uidata = StockStandardUiData().ToList();
            var apiData = StockStandardApiData(apiResponseData).ToList();
            CompareHelper.CompareTwoObjects(apiData, uidata);
        }
        public List<StockStandardUiModal> StockStandardApiData(DistributionCalculatorStockStandardDto apiResponse)
        {
            var apiStockStandardList = new List<StockStandardUiModal>();

            foreach (var response in apiResponse.Variants)
            {
                foreach (var motorization in response.SalesType)
                {
                    var stockStandard = new StockStandardUiModal();
                    stockStandard.Code = string.Concat(motorization.Baumuster, "-", motorization.Nst);
                    stockStandard.Description = motorization.Description;
                    stockStandard.CodeCondition = "-";
                    stockStandard.Motorization = "-";
                    stockStandard.V1 = (motorization.Share * 100).ToString() + "%";
                    apiStockStandardList.Add(stockStandard);
                }
            }

            foreach (var response in apiResponse.Variants)
            {
                foreach (var color in response.Color)
                {
                    var stockStandard = new StockStandardUiModal();
                    stockStandard.Code = (color.Code).ToString();
                    stockStandard.Description = (color.Description == null || color.Description?.Length == 0 ? "-" : color.Description?.ToString());
                    stockStandard.CodeCondition = (color.CodeCondition?.Length == 0 ? "-" : color.CodeCondition?.ToString());
                    stockStandard.Motorization = (color.SalesTypeInclude?.Length == 0 ? "-" : color.SalesTypeInclude?.ToString());
                    stockStandard.V1 = ((color.Share) * 100).ToString() + "%";
                    apiStockStandardList.Add(stockStandard);
                }
            }
            foreach (var response in apiResponse.Variants)
            {
                foreach (var Upholstery in response.Upholstery)
                {
                    var stockStandard = new StockStandardUiModal();
                    stockStandard.Code = (Upholstery.Code).ToString();
                    stockStandard.Description = (Upholstery.Description == null || Upholstery.Description?.Length == 0 ? "-" : Upholstery.Description?.ToString());
                    stockStandard.CodeCondition = (Upholstery.CodeCondition?.Length == 0 ? "-" : Upholstery.CodeCondition?.ToString());
                    stockStandard.Motorization = (Upholstery.SalesTypeInclude?.Length == 0 ? "-" : Upholstery.SalesTypeInclude?.ToString());
                    stockStandard.V1 = (Upholstery.Share * 100).ToString() + "%";
                    apiStockStandardList.Add(stockStandard);
                }
            }
            foreach (var response in apiResponse.Variants)
            {
                foreach (var SeriesEquipment in response.SeriesEquipment)
                {
                    var stockStandard = new StockStandardUiModal();
                    stockStandard.Code = ((SeriesEquipment.Code).ToString());
                    stockStandard.Description = (SeriesEquipment.Description == null || SeriesEquipment.Description?.Length == 0 ? "-" : SeriesEquipment.Description?.ToString());
                    stockStandard.CodeCondition = (SeriesEquipment.CodeCondition?.Length == 0 ? "-" : SeriesEquipment.CodeCondition?.ToString());
                    stockStandard.Motorization = (SeriesEquipment.SalesTypeInclude?.Length == 0 ? "-" : SeriesEquipment.SalesTypeInclude?.ToString());
                    stockStandard.V1 = (SeriesEquipment.Share * 100).ToString() + "%";
                    apiStockStandardList.Add(stockStandard);
                }
            }
            return apiStockStandardList;
        }
        public void DataValidationForGlobalTklDropDown(string stream, string typeClass, string runType)
        {
            VehicleConfiguratorDto vcObj = new VehicleConfiguratorDto();
            DistributionCalculatorDto dcObj = new DistributionCalculatorDto();
            string apiUrl = ApiEndpoints.ConfigDashboardVcDcEndpoint.Replace("{market}", TestExecutionFixture.Market).Replace("{runType}", runType).Replace("{typeClass}", typeClass);

            if (TestExecutionFixture.ProductStream.Equals(stream) && stream.Equals("PC"))
            {
                EnterAndSearchTypeClass(typeClass);
                apiUrl = apiUrl.Replace("{typeClass}", typeClass);
                var apiResponseData = ReadApiResponseData<ConfiguratorDashboardGridDto>(apiUrl, resource: "VC");
                if (runType.Equals("VC"))
                {
                    var uiData = ReadUiDataForVC();
                    var apiData = vcObj.ReadVCApiData(apiResponseData);
                    CompareData<VehicleConfiguratorDto>(apiData, uiData);
                }
                else if (runType.Equals("DC"))
                {
                    webDriver.ScrollToElement(webDriver.FindElement(By.XPath("//wb-text[text() ='Distribution Calculator']")));
                    NavigateVCDCTab("Distribution Calculator");
                    var uiData = ReadUiDataForDC();
                    var apiData = dcObj.ReadDCApiData(apiResponseData);
                    CompareData<DistributionCalculatorDto>(apiData, uiData);
                }
            }
            else if (TestExecutionFixture.ProductStream.Equals(stream) && stream.Equals("Vans"))
            {
                //DisplayAllTableColumnsFromSettings();
                EnterAndSearchTypeClass(typeClass);
                if (typeClass.Count() >= 4) typeClass = typeClass.Substring(0, 4);
                apiUrl = apiUrl.Replace("{typeClass}", typeClass);
                var apiResponseData = ReadApiResponseData<ConfiguratorDashboardGridDto>(apiUrl, resource: "VC");
                if (runType.Equals("VC_Vans"))
                {
                    var uiData = ReadUiDataForVC();
                    var apiData = vcObj.ReadVCApiData(apiResponseData);
                    CompareData<VehicleConfiguratorDto>(apiData, uiData);
                }
                else if (runType.Equals("DC_Vans"))
                {
                    webDriver.ScrollToElement(webDriver.FindElement(By.XPath("//wb-text[text() ='Distribution Calculator']")));
                    NavigateVCDCTab("Distribution Calculator");
                    var uiData = ReadUiDataForDC();
                    var apiData = dcObj.ReadDCApiData(apiResponseData);
                    CompareData<DistributionCalculatorDto>(apiData, uiData);
                }
            }
        }
        public void GridDataValidationForConfigurationSuggestions()
        {
            ConfigsSuggestionsDtoPc pcObj = new ConfigsSuggestionsDtoPc();
            ConfigsSuggestionsDtoVans vansObj = new ConfigsSuggestionsDtoVans();
            var runId = NavigateConfigurationsSuggestions(3);
            string apiUrl = ApiEndpoints.ConfigSuggestionsEndpoint.Replace("{market}", TestExecutionFixture.Market).Replace("{runId}", runId);
            //DisplayAllTableColumnsFromSettings();
            var apiResponseData = ReadApiResponseData<ConfigurationsSuggestions>(apiUrl, resource: "VC");

            if (TestExecutionFixture.ProductStream.Equals("PC"))
            {
                var uiData = ReadUiDataForConfigSuggestionsPc();
                var apiData = pcObj.ReadConfigSuggestionsApiData(apiResponseData);
                foreach (var item in uiData)
                {
                    if (item.Nst.Equals("SE0") | item.Nst.Equals("AT0"))
                        item.Nst = "000";
                }
                CompareData<ConfigsSuggestionsDtoPc>(apiData, uiData);
            }
            else if (TestExecutionFixture.ProductStream.Equals("Vans"))
            {
                var uiData = ReadUiDataForConfigSuggestionsVans();
                var apiData = vansObj.ReadConfigSuggestionsApiDataVans(apiResponseData).OrderBy(x => x.Rank).ToList();
                foreach (var item in uiData)
                {
                    if (item.Nst.Equals("SE0"))
                        item.Nst = "000";
                }
                CompareData<ConfigsSuggestionsDtoVans>(apiData, uiData);
            }
            webDriver.ScrollToElement(webDriver.FindElement(By.XPath("//wb-text[text() = 'Configuration Dashboard']")));
            webDriver.FindElement(By.XPath("//wb-text[text() = 'Configuration Dashboard']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public void GridDataValidationForOrdersConsidered()
        {
            OrdersConsideredDtoPc pcObj = new OrdersConsideredDtoPc();
            OrdersConsideredDtoVans vansObj = new OrdersConsideredDtoVans();
            var runId = NavigateOrdersConsidered(3);
            string apiUrl = ApiEndpoints.OrdersConsideredEndpoint.Replace("{market}", TestExecutionFixture.Market).Replace("{runId}", runId);
            //DisplayAllTableColumnsFromSettings();
            var apiResponseData = ReadApiResponseData<OrdersConsideredDto>(apiUrl, resource: "VC");
            if (TestExecutionFixture.ProductStream.Equals("PC"))
            {
                var uiData = ReadUiDataForOrdersConsidered();
                var apiData = pcObj.ReadOrdersConsideredApiData(apiResponseData);
                foreach (var item in uiData)
                {
                    if (item.Nst.Equals("SE0") | item.Nst.Equals("AT0"))
                        item.Nst = "000";
                }
                CompareData<OrdersConsideredDtoPc>(apiData, uiData);
            }
            else if (TestExecutionFixture.ProductStream.Equals("Vans"))
            {
                var uiData = ReadUiDataForOrdersConsideredVans();
                var apiData = vansObj.ReadOrdersConsideredApiDataVans(apiResponseData);
                foreach (var item in uiData)
                {
                    if (item.Nst.Equals("SE0"))
                        item.Nst = "000";
                }
                CompareData<OrdersConsideredDtoVans>(apiData, uiData);
            }
            webDriver.ScrollToElement(webDriver.FindElement(By.XPath("//wb-text[text() = 'Configuration Dashboard']")));
            webDriver.FindElement(By.XPath("//wb-text[text() = 'Configuration Dashboard']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public List<VehicleConfiguratorDto> ReadUiDataForVC()
        {
            // For mapping to Api Model
            return ReadDataFromGrid<VehicleConfiguratorDto>((cells) =>
            {
                var rowData = new VehicleConfiguratorDto();
                rowData = VehicleConfiguratorDto.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<DistributionCalculatorDto> ReadUiDataForDC()
        {
            // For mapping to Api Model
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return ReadDataFromGrid<DistributionCalculatorDto>((cells) =>
            {
                var rowData = new DistributionCalculatorDto();
                rowData = DistributionCalculatorDto.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<ConfigsSuggestionsDtoPc> ReadUiDataForConfigSuggestionsPc()
        {
            // For mapping to Api Model
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return ReadDataFromGrid<ConfigsSuggestionsDtoPc>((cells) =>
            {
                var rowData = new ConfigsSuggestionsDtoPc();
                rowData = ConfigsSuggestionsDtoPc.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<ConfigsSuggestionsDtoVans> ReadUiDataForConfigSuggestionsVans()
        {
            // For mapping to Api Model
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return ReadDataFromGrid<ConfigsSuggestionsDtoVans>((cells) =>
            {
                var rowData = new ConfigsSuggestionsDtoVans();
                rowData = ConfigsSuggestionsDtoVans.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<OrdersConsideredDtoPc> ReadUiDataForOrdersConsidered()
        {
            // For mapping to Api Model
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return ReadDataFromGrid<OrdersConsideredDtoPc>((cells) =>
            {
                var rowData = new OrdersConsideredDtoPc();
                rowData = OrdersConsideredDtoPc.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<OrdersConsideredDtoVans> ReadUiDataForOrdersConsideredVans()
        {
            // For mapping to Api Model
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            return ReadDataFromGrid<OrdersConsideredDtoVans>((cells) =>
            {
                var rowData = new OrdersConsideredDtoVans();
                rowData = OrdersConsideredDtoVans.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<string> ConfigurationDetailApiResponse(string resource, string runID, string tab)
        {
            if (!tab.Equals("Orders Considered"))
            {
                string externalRunID = webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell .wb-link')[0]").Text;
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                string endpoint = ApiEndpoints.ConfigurationID.Replace("{market}", TestExecutionFixture.Market).Replace("{runId}", runID).Replace("{ExternalRunID}", externalRunID);
                var configurationEquipment = ApiClient.GetResponse<PaginatedDto<List<ConfigurationDetails>>>(endpoint, resource).Result;
                if (TestExecutionFixture.ProductStream == "Vans")
                    configurationEquipment.Data[0].Codes = configurationEquipment.Data[0]
                      .Codes.FindAll(c => c.code.Length == 3 || c.code.Length == 4);
                else configurationEquipment.Data[0].Codes = configurationEquipment.Data[0]
                 .Codes.FindAll(c => c.code.Length == 3 || c.code.Length == 4);
                configurationEquipment.Data[0].Codes.ForEach(c =>
                {
                    if (c.code.Contains("#"))
                    {
                        c.code = c.code.Replace("#", "%23");
                    }
                });
                var codes = configurationEquipment.Data[0].Codes.Select(c => "codes=" + c.code).ToList();
                return codes;
            }
            else { return null; }

        }
        public Tuple<string, string> ClickonConfigurationID(string tab)
        {
            if (!tab.Equals("Orders Considered"))
            {
                string BaumasterNT;
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                if (TestExecutionFixture.ProductStream == "PC")
                    BaumasterNT = webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell .wb-text')[2]").Text;
                else BaumasterNT = webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell .wb-text')[3]").Text;
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell .wb-link')[0]").Click();
                BaumasterNT = BaumasterNT.Replace("AT0", "000").Replace("SE0", "000");
                string BM4 = BaumasterNT.Substring(0, 4);
                return Tuple.Create(BaumasterNT, BM4);
            }
            else { return null; }

        }
        public void Validate_Standard_Options_Packages_Popup(string code)
        {
            if (code.Equals("Configurations Suggestions"))
            {
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[1].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' }); ");
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[1]").Click();
                bool displayed = webDriver.FindElement(By.XPath("(//wb-text[contains(text(),'Standard Options & Packages')])[2]")).Displayed;
                if (displayed)
                {
                    webDriver.ExecuteJSScript("return document.querySelector('wb-modal-level').shadowRoot.querySelector('.close-button').shadowRoot.querySelector('button').click()");
                }
            }

        }
        public void Validate_Selected_Options_Popup(string code)
        {
            if (code.Equals("Orders Considered"))
            {
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[1].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' }); ");
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[1]").Click();
            }
            else
            {
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[2].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' }); ");
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[2]").Click();
            }
            bool displayed = webDriver.FindElement(By.XPath("(//wb-text[contains(text(),'Selected Options')])[2]")).Displayed;
            if (displayed)
            {
                webDriver.ExecuteJSScript("return document.querySelector('wb-modal-level').shadowRoot.querySelector('.close-button').shadowRoot.querySelector('button').click();")
              ;
            }
        }
        public void Validate_Selected_Packages_Popup(string code)
        {
            if (code.Equals("Orders Considered"))
            {
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[2].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' }); ");
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[2]").Click();
            }
            else
            {
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[3].scrollIntoView({ behavior: 'instant', block: 'center', inline: 'center' }); ");
                webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-cell wb-link')[3]").Click();
            }
            bool displayed = webDriver.FindElement(By.XPath("(//wb-text[contains(text(),'Selected Packages')])[2]")).Displayed;
            if (displayed)
            {
                webDriver.ExecuteJSScript("return document.querySelector('wb-modal-level').shadowRoot.querySelector('.close-button').shadowRoot.querySelector('button').click()")
              ;
            }
        }
        public void ClickOn_ExportAll(string code)
        {
            var Files = Directory.GetFiles(Path.Combine(TestExecutionFixture.DownloadFiles), "*.csv");
            foreach (var file in Files)
            {
                if (File.Exists(file))
                    File.Delete(file);

            }
            webDriver.ExecuteJSScript("return document.querySelectorAll('.icon--download')[0].click();");
            FileInfo latestFile = null;
            while (latestFile == null)
            {
                var excelFiles = Directory.GetFiles(Path.Combine(TestExecutionFixture.DownloadFiles), "*.csv");
                latestFile = excelFiles
                 .Select(f => new FileInfo(f))
                 .OrderByDescending(f => f.LastWriteTime)
                 .FirstOrDefault();
            }
            string file2 = Path.Combine(TestExecutionFixture.DownloadFiles, code + ".csv");
            File.Move(latestFile.FullName, file2);
        }
        public async void ExcelExportThroughUIAndAPIAssertTest(string code, string runId)
        {
            int rowCount = ExcelValidation(code);
            dynamic pagination = null;

            string apiUrl = ApiEndpoints.ConfigSuggestionsEndpoint.Replace("{market}", TestExecutionFixture.Market).Replace("{runId}", runId);
            pagination = ReadApiResponseData<PaginatedDto<List<ConfigurationsSuggestions>>>(apiUrl, resource: "VC");
            int totalcount = pagination.Pagination.totalItems;
            Assert.Equal(totalcount, rowCount);
            string testFile = Path.Combine(TestExecutionFixture.DownloadFiles, code + ".xlsx");
            try
            {
                File.Exists(testFile);
                File.Delete(testFile);
            }
            catch
            {
                File.Exists(testFile);
                File.Delete(testFile);
            }

        }
        public int ExcelValidation(string code)
        {
            var webData = new List<string>();
            var elements = webDriver.FindElements(By.XPath("//wb-table-header[position() > 1]"));
            foreach (var element in elements)
            {
                webData.Add(element.Text);
            }
            var excelData = new List<string>();
            string testFile = Path.Combine(TestExecutionFixture.DownloadFiles, code + ".csv");
            int rowCount;
            var lines = File.ReadAllLines(testFile).ToList();
            rowCount = lines.Count() - 1;

            return rowCount;
        }

    }
}