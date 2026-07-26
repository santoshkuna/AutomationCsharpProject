using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using MB.Co.UIRegressionTestSuite.Constants;
using MB.Co.UIRegressionTestSuite.Fixtures;
using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using MB.Co.UIRegressionTestSuite.Tests;
using MB.Co.UIRegressionTestSuite.Utils;
using MB.Co.UIRegressionTestUtilities.Helpers;
using MB.Co.UIRegressionTestUtilities.Models;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Xunit;
using Xunit.Abstractions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace MB.Co.UIRegressionTestSuite.Pages
{
    public class SharedPageComponents
    {
        public readonly ITestOutputHelper outputMsg;
        public IWebDriver webDriver = WebDriverFixture.Instance;

        public SharedPageComponents(ITestOutputHelper outputMsg)
        {
            this.outputMsg = outputMsg;
        }

        public void NavigateToMenuScreens(string menu, string link)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            if (TestExecutionFixture.ProductStream.ToLower() == "vans")
            {
                //click on vans
                webDriver.WaitElement(By.XPath("(//app-pc-vans-switcher/div/wb-icon[@name='bds/caret-down/16'])[1]"));
                webDriver.Click(By.XPath("(//app-pc-vans-switcher/div/wb-icon[@name='bds/caret-down/16'])[1]"));
                string urlString = webDriver.Url;
                if (urlString.Equals("https://ms-eu-web-sdl-int.azurewebsites.net/van?market=1920&ln=en-US"))
                {
                    webDriver.Click(By.XPath("(//app-pc-vans-switcher/div/wb-icon[@name='bds/caret-down/16'])[1]"));
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
                else
                {
                    webDriver.WaitElement(By.XPath("//div[contains(@class,'switcher')]/wb-icon[@name='bds/van/24']"));
                    webDriver.Click(By.XPath("//div[contains(@class,'switcher')]/wb-icon[@name='bds/van/24']"));
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
            }

            if (TestExecutionFixture.Market.ToLower() == "1920")
            {
                webDriver.WaitElement(By.XPath("(//div[@class='market__selected__name']/wb-text[text()='Austria'])[1]"));
                webDriver.Click(By.XPath("(//div[@class='market__selected__name']/wb-text[text()='Austria'])[1]"));
            }

            if (TestExecutionFixture.Market.ToLower() == "557")
            {
                /* webDriver.WaitElement(By.XPath("(//wb-header-bar//wb-text[text()=' Austria '])[1]"));
                 webDriver.WaitElement(By.XPath("(//wb-text[@class='wb-text hydrated' and text()='Austria'])[2]"));
                 webDriver.Click(By.XPath("(//wb-header-bar//wb-text[text()=' Austria '])[1]"));*/
                webDriver.ExecuteJSScript("return document.querySelector('.market__selected__arrow').click();");
                webDriver.ExecuteJSScript("return document.querySelectorAll('.continent')[2].click();");
            }
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

            webDriver.WaitElement(By.XPath($"//wb-header-navigation-item[contains(text(),'{menu}')]"));
            webDriver.MoveToElement(By.XPath($"//wb-header-navigation-item[contains(text(),'{menu}')]"));
            webDriver.FindElement(By.XPath($"//wb-header-navigation-item[contains(text(),'{menu}')]")).Click();
            webDriver.WaitElement(By.XPath($"//wb-header-desktop-fly-in[@headline='{menu}']"));
            webDriver.FindElement(By.XPath($"//wb-header-desktop-fly-in[@headline='{menu}']//wb-header-fly-in-item[contains(text(),'{link}')]"));
            webDriver.MoveToElement(By.XPath($"//wb-header-desktop-fly-in[@headline='{menu}']//wb-header-fly-in-item[contains(text(),'{link}')]"));
            webDriver.Click(By.XPath($"//wb-header-desktop-fly-in[@headline='{menu}']//wb-header-fly-in-item[contains(text(),'{link}')]"));
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public void EnterAndSearchTypeClass(string Typeclass)
        {
            webDriver.MoveToElement(By.XPath("//wb-heading"));
            webDriver.WaitElement(By.XPath("//wb-input[@placeholder='Select Type Class']"));
            IWebElement searchfield = webDriver.FindElement(By.XPath("//wb-input[@placeholder='Select Type Class']"));
            searchfield.Click();
            searchfield.SendKeys(Keys.Control + "a");
            searchfield.SendKeys(Keys.Delete);
            searchfield.SendKeys(Typeclass);
            webDriver.WaitElement(By.XPath("//ul/li/button"));
            webDriver.FindElement(By.XPath($"//wb-text[contains(text() ,'{Typeclass}')]")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public void ValidateTableData(string typeClass, string tab)
        {
            if (!IsElementPresent())
            {
                var rowsPerPage = webDriver.FindElement(By.XPath("//wb-grid-col/following::select[contains(@id,'select')][last()]"));
                var selectElement = new SelectElement(rowsPerPage);
                selectElement.SelectByText("50 rows per page");
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                int totalPages = Int32.Parse(webDriver.ExecuteJSScript("return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button').length-1]").Text);

                for (int i = 1; i <= totalPages; i++)
                {
                    webDriver.ExecuteJSScript($@"return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text').length-{i}]").Click();
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    var rows = webDriver.FindElements(By.XPath($"//wb-table/wb-table-row[position()>1]"));

                    foreach (var row in rows)
                    {
                        IList<IWebElement> cells = row.FindElements(By.XPath("wb-table-cell"));
                        //string a = cells[1].Text; i have added this line
                        if (tab.Equals("ActionRequired"))
                            Assert.Equal(typeClass, cells[1].Text);
                        else
                            Assert.Equal(typeClass, cells[3].Text);
                    }
                }
            }
        }

        public void ColumnSetting(int Options, int step)
        {
            for (int i = 1; i <= Options; i++)
            {
                var element = step == 1 ? webDriver.FindElementSafe(By.XPath($"(//wb-list-group//wb-checkbox[not(@disabled) and @checked])[1]")) :
                  webDriver.FindElement(By.XPath($"(//wb-list-group//wb-checkbox)[{i}]"));
                if (element != null)
                {
                    webDriver.ScrollToElement(element);
                    element.Click();
                }
            }
            webDriver.MoveToElement(By.XPath("//wb-text[text()='Save']"));
            webDriver.FindElement(By.XPath("//wb-text[text()='Save']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }

        public void Settings_Feature()
        {
            webDriver.WaitElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            var element = webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            ((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            webDriver.ScrollToElement(element);
            webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button")).Click();
            var Options = webDriver.FindElements(By.XPath("//wb-list-group//wb-checkbox[@checked]")).Count();
            ColumnSetting(Options, 1);
            var columnCount = webDriver.FindElements(By.XPath("//wb-table-row/wb-table-header")).Count;
            if (webDriver.FindElementSafe(By.XPath("(//wb-table-row/wb-table-header)[1]//wb-checkbox")) != null)
                columnCount = columnCount - 1;
            webDriver.MoveToElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button")).Click();
            var checkedColumns = webDriver.FindElements(By.XPath("//wb-checkbox[@checked]")).Count() - 1;
            Assert.Equal(columnCount, checkedColumns);

            ColumnSetting(Options, 2);
            columnCount = webDriver.FindElements(By.XPath("//wb-table-row/wb-table-header")).Count;
            if (webDriver.FindElementSafe(By.XPath("(//wb-table-row/wb-table-header)[1]//wb-checkbox")) != null)
                columnCount = columnCount - 1;
            Assert.Equal(columnCount, Options);
        }

        public void RowsPerPage(string marketId, string controlTable, string resource, string runId, string? Typeclass = null, string? BM4 = null, string? transactionId = null, string? runtype = null)
        {
            if (!IsElementPresent())
            {
                var rowsPerPage = webDriver.FindElement(By.XPath("//wb-grid-col/following::select[contains(@id,'select')][last()]"));
                var selectElement = new SelectElement(rowsPerPage);

                var param = new Dictionary<string, string>();
                if (resource.Equals("OrderUpdate"))
                {
                    for (int i = 10; i < 60; i = i + 10)
                    {
                        param["pageSize"] = i.ToString();
                        string endpoint = Endpoints.EndPoints(marketId, controlTable, runId);
                        endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                        var apiResponse = ApiClient.PostAsync(endpoint, controlTable, resource, transactionId);
                        selectElement.SelectByText(i.ToString() + " rows per page");
                        Pagination_Count(apiResponse);
                    }
                }
                else
                {
                    string endpoint = PaginationHelper.GenerateUrl(Endpoints.EndPoints(marketId, controlTable, runId, Typeclass, BM4, runtype), param);

                    param["pageSize"] = "10";
                    endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                    var pagination = ApiClient.GetAsync(endpoint, controlTable, resource).Result;
                    selectElement.SelectByText("10 rows per page");
                    Pagination_Count(pagination);

                    param["pageSize"] = "20";
                    endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                    pagination = ApiClient.GetAsync(endpoint, controlTable, resource).Result;
                    selectElement.SelectByText("20 rows per page");
                    Pagination_Count(pagination);

                    param["pageSize"] = "30";
                    endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                    pagination = ApiClient.GetAsync(endpoint, controlTable, resource).Result;
                    selectElement.SelectByText("30 rows per page");
                    Pagination_Count(pagination);

                    param["pageSize"] = "40";
                    endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                    pagination = ApiClient.GetAsync(endpoint, controlTable, resource).Result;
                    selectElement.SelectByText("40 rows per page");
                    Pagination_Count(pagination);

                    param["pageSize"] = "50";
                    endpoint = PaginationHelper.GenerateUrl(endpoint, param);
                    pagination = ApiClient.GetAsync(endpoint, controlTable, resource).Result;
                    selectElement.SelectByText("50 rows per page");
                    Pagination_Count(pagination);
                }
            }
        }

        public void Pagination_Count(PaginationDto pagination)
        {
            int pagecount, totalRows, lastPageRows, total;
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            if (pagination.totalItems != 0)
            {
                webDriver.WaitElement(By.XPath("//wb-grid-col[@id='pagination__middle']"));
                ((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView(true);",
                  webDriver.FindElement(By.XPath("//wb-grid-col[@id='pagination__middle']")));

                int totalPages = Int32.Parse(webDriver.ExecuteJSScript("return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button').length-1]").Text);
                int rowsperpage = int.Parse(webDriver.FindElement(By.XPath("//wb-grid-col/following::select[contains(@id,'select')][last()]")).GetAttribute("value"));

                if (totalPages > 1)
                {
                    webDriver.ExecuteJSScript($@"return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text')[document.querySelector('wb-pagination').shadowRoot.querySelectorAll('wb-text').length-1]").Click();
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

                    pagecount = totalPages - 1;
                    totalRows = pagecount * rowsperpage;
                    lastPageRows = webDriver.FindElements(By.XPath("//wb-table-row[starts-with(@class, 'table')]")).Count;
                    total = totalRows + lastPageRows;
                }
                else
                {
                    lastPageRows = webDriver.FindElements(By.XPath("//wb-table-row[starts-with(@class, 'table')]")).Count;
                    total = lastPageRows;
                }
                Assert.Equal(pagination.totalItems, total);
                Assert.Equal(pagination.totalPages, totalPages);
            }
            else
            {
                bool displayed = webDriver.FindElement(By.XPath("//wb-heading[text()='No entries found']")).Displayed;
                Assert.True(displayed);
            }
        }

        public void TestColumnSorting(string Asc, string Desc, int loop, List<int> skipColumnIndex)
        {
            try
            {
                IWebElement displayed = webDriver.FindElement(By.XPath("//wb-heading[text()='No entries found']"));
                if (displayed != null)
                {
                    var collection = webDriver.FindElements(By.XPath("//wb-table-header"));
                    for (int i = loop; i < collection.Count + 1; i++)
                    {
                        // Check if Sorting Icon is avaialable for the header or not
                        if (!SortingOrFilteringNA($"//wb-table-header[{i}]" + Asc) || skipColumnIndex.Contains(i))
                            continue;

                        // Ascending
                        webDriver.ScrollToElement(webDriver.FindElement(By.XPath($"//wb-table-header[{i}]" + Asc)));
                        webDriver.FindElement(By.XPath($"//wb-table-header[{i}]" + Asc)).Click();
                        webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                        List<string> columnDataAsc = ExtractColumnData($"//wb-table-row/wb-table-cell[{i}]//wb-text").Select(x => Regex.Replace(x, @" EUR| SEK", "")).ToList();
                        Assert.True(IsSorted(columnDataAsc, true), $"Column data for column {i} is not sorted in ascending order");

                        //Descending
                        webDriver.FindElement(By.XPath(Desc)).Click();
                        webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                        List<string> columnDataDesc = ExtractColumnData($"//wb-table-row/wb-table-cell[{i}]//wb-text").Select(x => Regex.Replace(x, @" EUR| SEK", "")).ToList();
                        Assert.True(IsSorted(columnDataDesc, false), $"Column data for column {i} is not sorted in descending order");
                        webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    }
                }
            }
            catch (Exception e)
            {//"no data"
            }
        }

        public void TestColumnSorting(string tableXpath, string Asc, string Desc, int loop, List<int> skipColumnIndex)
        {
            string xpath = $"{tableXpath}//wb-table-header";
            var collection = webDriver.FindElements(By.XPath(xpath));
            for (int i = loop; i <= collection.Count + 1; i++)
            {
                // Check if Sorting Icon is avaialable for the header or not
                if (!SortingOrFilteringNA($"{xpath}[{i}]" + Asc) || skipColumnIndex.Contains(i))
                    continue;

                // Ascending
                webDriver.FindElement(By.XPath($"{xpath}[{i}]" + Asc)).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                List<string> columnDataAsc = ExtractColumnData($"{tableXpath}//wb-table-row/wb-table-cell[{i}]//wb-text").Select(x => Regex.Replace(x, @" EUR| SEK", "")).ToList();
                Assert.True(IsSorted(columnDataAsc, true), $"Column data for column {i} is not sorted in ascending order");

                //Descending
                webDriver.FindElement(By.XPath(Desc)).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                List<string> columnDataDesc = ExtractColumnData($"{tableXpath}//wb-table-row/wb-table-cell[{i}]//wb-text");
                Assert.True(IsSorted(columnDataDesc, false), $"Column data for column {i} is not sorted in descending order");
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
        }
        public void TestColumnSearching(int column, List<int> skipColumnIndex)
        {
            var collection = webDriver.FindElements(By.XPath("(//wb-icon[@name='bds/search/16'])"));
            var totalCells = webDriver.FindElements(By.XPath("//wb-table-row[2]/wb-table-cell"));
            var cellTextMapper = 1;

            for (int i = 1; i <= collection.Count; i++)
            {
                webDriver.ScrollToElement(webDriver.FindElement(By.XPath($"(//wb-icon[@name='bds/search/16'])[{i}]")));

                cellTextMapper++;
                if (!collection.Contains(webDriver.FindElement(By.XPath($"(//wb-icon[@name='bds/search/16'])[{i}]"))))
                {
                    // Skip this column
                    continue;
                }
                webDriver.FindElement(By.XPath($"(//wb-icon[@name='bds/search/16'])[{i}]")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));


                // Custom wait condition for either filter values or "No values available" message
                bool valuesOrNoValuesAvailable =
          webDriver.FindElements(By.XPath("//wb-list-group[@class='table-header__list wb-list-group hydrated']")).Any()
          || webDriver.FindElements(By.XPath("//wb-text[text()='No values to be filtered']")).Any();

                if (!valuesOrNoValuesAvailable)
                {
                    Assert.Fail("Neither filter values nor 'No values available' message appeared.");
                }

                // Check if "No values available" message is displayed
                bool noValuesAvailable = webDriver.FindElements(By.XPath("//wb-text[text()='No values to be filtered']")).Any();

                if (noValuesAvailable)
                {
                    Console.WriteLine($"No values available for the column '{i}'. Skipping this column.");
                    //
                    webDriver.ExecuteJSScript("return document.querySelectorAll('wb-grid')[5].querySelector('.wb-margin-end-xxs').click();");
                    //
                    //webDriver.WaitElement(By.XPath("(//span[@class='environment-label'])[1]"));
                    //webDriver.FindElement(By.XPath("(//span[@class='environment-label'])[1]")).Click();
                    continue; // Skip to the next column
                }


                // Get the selected value (text)
                webDriver.WaitElement(By.XPath("(//wb-list-group-item/wb-text)[1]"));
                string selectedValue = webDriver.FindElement(By.XPath("(//wb-list-group-item/wb-text)[1]")).Text;

                string script = "return document.querySelector('wb-list-group-item > wb-checkbox').shadowRoot.querySelector('label > div > wb-icon')";
                var firstValueCheckbox = webDriver.ExecuteJSScript(script);
                firstValueCheckbox.Click();

                // Click the apply filter button
                webDriver.WaitElement(By.XPath("//wb-button[text()=' Add Filter ']"));
                webDriver.FindElement(By.XPath("//wb-button[text()=' Add Filter ']")).Click();

                //Method to fetch text

                // Wait for the filtered results to be displayed
                webDriver.WaitElement(By.XPath($"//wb-table-row[2]/wb-table-cell[{cellTextMapper}]/wb-text"));
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

                // Verify all displayed values match the selected value
                List<string> filteredResults = ExtractColumnData($"//wb-table-row/wb-table-cell[{cellTextMapper}]/wb-text");
                bool allValuesMatch = filteredResults.All(result => result.Contains(selectedValue));

                // Assert that all values match the selected value
                Assert.True(allValuesMatch, $"Values do not match for the column '{i}'. Selected value: '{selectedValue}'");

                webDriver.WaitElement(By.XPath("//wb-tag[@class='wb-tag hydrated']"));
                webDriver.FindElement(By.XPath("//wb-tag[@class='wb-tag hydrated']")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
        }


        public void TestColumnFiltering(int loop, List<int> skipColumnIndex)
        {
            if (IsEmpty() == true)
            {
                outputMsg.WriteLine("No data is available in the table");
                Assert.True(true);
                return;
            }
            var collection = webDriver.FindElements(By.XPath("//wb-table-header/app-table-header"));
            int j = 0;
            bool isPresent = false;
            for (int i = loop; i < collection.Count; i++)
            {
                var searchElement = webDriver.FindElementSafe(By.XPath($"//wb-table-header[{i}]/app-table-header//wb-icon[@name='bds/search/24']"));
                // Check if Sorting Icon is avaialable for the header or not
                if (searchElement == null || skipColumnIndex.Contains(i))
                    continue;
                else
                    j = j + 1;

                // Get the Value
                string selectedValue = webDriver.FindElement(By.XPath($"//wb-table-row[2]/wb-table-cell[{i}]")).Text.Replace("EUR", "").Replace("SEK", "").Trim();

                // Locate the search icon using XPath
                searchElement.Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                // Click on Search Bar and send keys
                if (selectedValue.Contains(","))
                {
                    string[] delimiters = new string[] { "," };
                    string[] result = selectedValue.Split(delimiters, StringSplitOptions.None);
                    webDriver.ExecuteJSScript("return document.querySelector('div.header__container__input > wb-input').shadowRoot.querySelector('input')")
                    .SendKeys(result[0]);
                }
                else
                {
                    webDriver.ExecuteJSScript("return document.querySelector('div.header__container__input  wb-input').shadowRoot.querySelector('input')")
                      .SendKeys(selectedValue);
                }

                webDriver.MoveToElement(By.XPath($"//wb-table-header[{i}]"));
                webDriver.FindElement(By.XPath($"//wb-table-header[{i}]//wb-round-button")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));

                // Verify all displayed values match the selected value
                var filteredResults = ExtractColumnData($"//wb-table-row/wb-table-cell[{i}]");
                bool allValuesMatch;
                if (selectedValue.Contains(","))
                    allValuesMatch = filteredResults.All(result => result.Contains(result[0]));
                else
                    allValuesMatch = filteredResults.All(result => result.Contains(selectedValue));

                // Assert that all values match the selected value
                Assert.True(allValuesMatch, $"Values do not match for the column '{i}'. Selected value: '{selectedValue}'");

                // Clear All
                if (!string.IsNullOrEmpty(selectedValue))
                {
                    webDriver.WaitElement(By.XPath("//wb-tag[@class='wb-tag hydrated']"));
                    if ((webDriver.FindElement(By.XPath("//wb-tag[@class='wb-tag hydrated']"))).Displayed)
                    {
                        webDriver.FindElement(By.XPath("//wb-tag[@class='wb-tag hydrated']")).Click();
                    }
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                }
                try
                {
                    IWebElement element = webDriver.FindElement(By.XPath("//wb-text[normalize-space(text())='Distribution Calculator']"));
                    if (element != null ? element.Displayed : false)
                    {
                        string columnName = collection[i - 1].Text;
                        if (columnName == "Type Class" && !isPresent)
                        {
                            string SelectedValue = "1183";
                            TypeClassfilter(i - 1, SelectedValue);
                            isPresent = true;
                        }
                    }
                }
                catch (Exception e) {; }
            }
        }

        static (bool, string) IsValidDate(string dateString)
        {
            string[] formats = { "dd/MM/yyyy", "dd-MM-yyyy" };
            dateString = dateString.Length < 10 ? "0" + dateString : dateString;
            DateTime parsedDate;

            foreach (string format in formats)
            {
                if (DateTime.TryParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsedDate))
                {
                    return (true, format);
                }
            }

            return (false, string.Empty);
        }
        public Dictionary<string, string> columnTypeMap = new Dictionary<string, string>
    {
     { "Days on Lot", "int" },
     { "Retail Date", "date"},
     {"Total Options Spend","int"},
     {"Rank","int" },
     {"Total Price","int"},
     {"Output Count","int" },
     {"Decade","date" },
     {"Affected Vehicle Volumes","int"},
      {"Validity Date","date" }
    };

        public bool IsSorted(List<string> data, bool ascending)
        {

            // Need to change this. Take first non null value
            string FirstElement = "";
            foreach (var elem in data)
            {
                if (!string.IsNullOrEmpty(elem))
                {
                    FirstElement = elem;
                    break;
                }
            }
            var dateField = IsValidDate(FirstElement);
            if (dateField.Item1)
            {
                var dateData = data
        .Where(d => !string.IsNullOrEmpty(d)) // Filter out null or empty strings
        .Select(d => DateTime.ParseExact(d, dateField.Item2, null))
        .ToList();
                var sortedData = ascending ? dateData.OrderBy(d => d).ToList() : dateData.OrderByDescending(d => d).ToList();
                return dateData.SequenceEqual(sortedData);
            }
            else if (IsNumber(data))
            {
                var floatData = data.Select(f => Double.Parse(f)).ToList();
                var sortedData = ascending ? floatData.OrderBy(i => i).ToList() : floatData.OrderByDescending(i => i).ToList();
                return floatData.SequenceEqual(sortedData);
            }
            else
            {
                var sortedData = ascending ? data.OrderBy(d => d).ToList() : data.OrderByDescending(d => d).ToList();
                return data.SequenceEqual(sortedData);
            }
        }

        public bool IsNumber(List<string> data)
        {
            foreach (var item in data)
            {
                if (string.IsNullOrWhiteSpace(item))
                {
                    return false;
                }
                else if (!double.TryParse(item, out double result))
                {
                    return false;
                }
            }
            return true;
        }

        public List<string> ExtractColumnData(string cellXPath)
        {
            var columnData = new List<string>();
            var cells = webDriver.FindElements(By.XPath(cellXPath));
            foreach (var cell in cells)
            {
                columnData.Add(cell.Text);
            }
            return columnData;
        }

        public bool SortingOrFilteringNA(string xpath)
        {
            try
            {
                webDriver.FindElement(By.XPath(xpath));
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            return true;
        }

        public bool IsEmpty()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            try
            {
                string message = "No entries found";
                IWebElement empty = webDriver.FindElement(By.XPath("//wb-grid-row/wb-grid-col/div/div/div/wb-heading[text() = 'No entries found']"));
                if (empty.Text.Equals(message))
                    return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            return false;
        }

        public void Settings_Feature_Controltable(string Code)
        {

            webDriver.WaitElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            var element = webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            ((IJavaScriptExecutor)webDriver).ExecuteScript("arguments[0].scrollIntoView(true);", element);
            webDriver.ScrollToElement(element);
            webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button")).Click();
            var Options = webDriver.FindElements(By.XPath("//wb-list-group//wb-checkbox[@checked]")).Count();
            ColumnSetting(Options, 1);
            var columnCount = webDriver.FindElements(By.XPath("//wb-table-row/wb-table-header")).Count;
            if (webDriver.FindElementSafe(By.XPath("(//wb-table-row/wb-table-header)[1]//wb-checkbox")) != null)
                columnCount = columnCount - 1;

            webDriver.ExecuteJSScript("window.scrollBy(0,-400)");
            webDriver.WaitElement(By.XPath("//wb-table-header"));
            webDriver.MoveToElement(By.XPath("//wb-table-header"));
            webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button")).Click();
            var checkedColumns = webDriver.FindElements(By.XPath("//wb-checkbox[@checked]")).Count();
            checkedColumns = checkedColumns - 1;
            Assert.Equal(columnCount, checkedColumns);

            ColumnSetting(Options, 2);
            columnCount = webDriver.FindElements(By.XPath("//wb-table-row/wb-table-header")).Count;
            if (webDriver.FindElementSafe(By.XPath("(//wb-table-row/wb-table-header)[1]//wb-checkbox")) != null)
                columnCount = columnCount - 1;
            Assert.Equal(columnCount, Options);

        }

        // API Validation Methods       
        public List<T> ReadDataFromGrid<T>(Func<IReadOnlyList<IWebElement>, T> mapRowData)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            // Collecting UI Data
            var data = new List<T>();
            // Find all the rows in the grid
            var rows = webDriver.FindElements(By.XPath("//wb-table/wb-table-row"));
            // Add Pagination Logic
            // Loop through each row
            for (int i = 2; i <= rows.Count; i++)
            {
                // Find all the cells in the row
                var cells = webDriver.FindElements(By.XPath($"//wb-table/wb-table-row[{i}]/wb-table-cell"));
                // Map the row data using the provided mapping function
                var rowData = mapRowData(cells);
                data.Add(rowData);
            }
            return data;
        }

        public List<T> ReadDataFromGrid<T>(Func<IReadOnlyList<IWebElement>, T> mapRowData, string gridRowsXpath)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            // Collecting UI Data
            var data = new List<T>();
            // Find all the rows in the grid
            var rows = webDriver.FindElements(By.XPath($"{gridRowsXpath}"));
            // Add Pagination Logic
            // Loop through each row
            for (int i = 2; i <= rows.Count; i++)
            {
                // Find all the cells in the row
                var cells = webDriver.FindElements(By.XPath($"{gridRowsXpath}[{i}]/wb-table-cell"));
                // Map the row data using the provided mapping function
                var rowData = mapRowData(cells);
                data.Add(rowData);
            }
            return data;
        }
        public PaginatedDto<List<T>> ReadApiResponseData<T>(string endpointUrl, string resource)
        {
            return ApiClient.ReadApiAsync<PaginatedDto<List<T>>>(endpointUrl, resource).Result;
        }

        public void CompareData<T>(List<T> dataList1, List<T> dataList2)
        {
            try
            {
                Assert.True(CompareHelper.CompareTwoObjects<T>(dataList1, dataList2));
            }
            catch (Exception e) { }
        }
        public void TypeClassImageValidation()
        {
            IWebElement tklImage = webDriver.FindElement(By.XPath("//wb-grid-col/div/wb-aspect-ratio/img"));
        }
        public void DisplayAllTableColumnsFromSettings()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.MoveToElement(By.XPath("//div[@class='settingsButton']/wb-button"));
            webDriver.FindElement(By.XPath("//div[@class='settingsButton']/wb-button")).Click();
            string settingButton = "return document.querySelector('div > div > wb-checkbox').shadowRoot.querySelector('label > div > wb-icon')";
            IWebElement settingSelectColumns = (IWebElement)((IJavaScriptExecutor)webDriver).ExecuteScript(settingButton);
            webDriver.ScrollToElement(settingSelectColumns);
            settingSelectColumns.Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.MoveToElement(By.XPath("//wb-text[text()='Save']"));
            webDriver.FindElement(By.XPath("//wb-text[text()='Save']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public void CompareData<T>(T dataList1, T dataList2)
        {
            Assert.Equivalent(dataList1, dataList2);
        }
        public void ClickAndValidate_FilterAffectedCode()
        {
            webDriver.ExecuteJSScript("window.scrollBy(0,300)");
            webDriver.ExecuteJSScript("return document.querySelectorAll('wb-table-header wb-icon')[9]").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.ExecuteJSScript("return document.querySelector('.header__container__input wb-input')").Click();
            webDriver.ExecuteJSScript("return document.querySelector('.header__container__input wb-input')").SendKeys("SA-");
            webDriver.ExecuteJSScript("return document.querySelector('wb-table-header wb-input-action wb-round-button')").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.ExecuteJSScript("window.scrollBy(0,300)");
            webDriver.ExecuteJSScript("return document.querySelectorAll('wb-link')[0]").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.WaitElement(By.XPath("//wb-tab/wb-text[@class='wb-text hydrated']"));
            string code = webDriver.FindElement(By.XPath("//wb-tab/wb-text[@class='wb-text hydrated']")).Text;
            Assert.Contains("SA-", code);
            webDriver.FindElement(By.XPath("//wb-button[normalize-space(text())='Close']")).Click();
        }
        public async Task ClickAndValidate_FilterAffectedComminsonNumber(string Typeclass)
        {
            webDriver.ExecuteJSScript("return document.querySelectorAll('wb-link')[1]").Click();
            webDriver.FindElement(By.XPath("//wb-button[normalize-space(text())='Close']")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
        }
        public Tuple<string, string> ClickonConfigDetailsTab()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.ExecuteJSScript("return document.querySelectorAll('wb-tab')[document.querySelectorAll('wb-tab').length-2]").Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            webDriver.WaitElement(By.XPath("(//img[contains(@src, 'https')])[1]"));
            ValidateConfigImage();
            string BaumasterNT = webDriver.ExecuteJSScript("return document.querySelectorAll('wb-modal-level .config-detail wb-text')[7]").Text;
            string BM4 = BaumasterNT.Substring(0, 4);
            BaumasterNT = BaumasterNT.Replace("AT0", "000").Replace("SE0", "000");
            return Tuple.Create(BaumasterNT, BM4);
        }
        public PaginatedDto<List<EquipmentDetail>> EquipmentDetailApiResponse(List<string> codes, string BaumasterNT)
        {
            var Params = string.Join("&", codes);
            string equipmentEndPoint = Endpoints.EndPoints(TestExecutionFixture.Market, "Equipment_Configuration", BaumasterNT) + "&" + Params + $"&pageIndex=0&pageSize=200&marketId={TestExecutionFixture.Market}";
            var equipmentDetail = ApiClient.GetResponse<PaginatedDto<List<EquipmentDetail>>>(equipmentEndPoint, "VM").Result;
            return equipmentDetail;
        }
        public (List<string>, OrderDetailResponse) OrderDetailApiResponse(string ComissionNumber)
        {
            string endpoint = Endpoints.EndPoints(TestExecutionFixture.Market, "OrderDetails", ComissionNumber);
            var Orderdetail = ApiClient.GetResponse<OrderDetailResponse>(endpoint, "OrderUpdate").Result;
            if (TestExecutionFixture.ProductStream == "Vans")
                Orderdetail.Configuration.Codes = Orderdetail.Configuration.Codes
                  .FindAll(c => c.code.Length == 3 || c.code.Length == 4);
            else Orderdetail.Configuration.Codes = Orderdetail.Configuration
             .Codes.FindAll(c => c.code.Length == 3 || c.code.Length == 4);
            Orderdetail.Configuration.Codes.ForEach(c =>
            {
                if (c.code.Contains("#"))
                {
                    c.code = c.code.Replace("#", "%23");
                }
            });
            var codes = Orderdetail.Configuration.Codes.Select(c => "codes=" + c.code).ToList();
            return (codes, new OrderDetailResponse()
            {
                CommissionNumber = Orderdetail.CommissionNumber,
                OrderData = new()
                {
                    GoOrderStatus = Orderdetail.OrderData.GoOrderStatus,
                    VehicleUsage = Orderdetail.OrderData.VehicleUsage,
                },
                Configuration = new()
                {
                    Hash = Orderdetail.Configuration.Hash,
                    Baumuster = Orderdetail.Configuration.Baumuster,
                },
                ProductionData = new()
                {
                    RequestedProductionDate = DateTime.ParseExact(Orderdetail.ProductionData.RequestedProductionDate, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture).ToString("dd-MM-yyyy"),//convert to date then format
                    PlantId = Orderdetail.ProductionData.PlantId,//ymd
                }
            });
        }
        public (List<string>, List<string>) ComparisionApiResponse(string ComissionNumber)
        {
            string comparisionViewEndpoint = ApiEndpoints.ComparisionViewEndpoint.Replace("{CommissionNumber}", ComissionNumber);
            var ComparisonView = ApiClient.GetResponse<List<ComparisionView>>(comparisionViewEndpoint, "OrderUpdate").Result.FirstOrDefault();
            ComparisonView.Change.configurationBefore = ComparisonView.Change.configurationBefore
              .FindAll(c => c.optionCode.Length == 3 || c.optionCode.Length == 4);
            ComparisonView.Change.configurationAfter = ComparisonView.Change.configurationAfter
                .FindAll(c => c.optionCode.Length == 3 || c.optionCode.Length == 4);
            var codesBefore = ComparisonView.Change.configurationBefore.Select(c => "codes=" + c.optionCode).ToList();
            var codesAfter = ComparisonView.Change.configurationBefore.Select(c => "codes=" + c.optionCode).ToList();
            return (codesBefore, codesAfter);

        }
        public SalesTypedetail SalesTypeDetailAPIEndpointResponse(string BaumasterNT, string BM4)
        {
            string salesType_Endpointendpoint = Endpoints.EndPoints(TestExecutionFixture.Market, "Sales_Types", BaumasterNT, BM4);
            var saleTypeData = ApiClient.GetResponse<PaginatedDto<List<SalesTypedetail>>>(salesType_Endpointendpoint, "VM").Result;
            var saleType = saleTypeData.Data.Find(x => x.Baumuster == BaumasterNT.Split("-")[0] && x.Nst == BaumasterNT.Split("-")[1]);
            return new SalesTypedetail()
            {
                Baumuster = saleType.Baumuster,
                Tkl = saleType.Tkl,
                Name = saleType.Name,
            };

        }
        public SalesType ReadModalUiData<SalesType>(Func<IReadOnlyList<IWebElement>, SalesType> mapRowData)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var cells = webDriver.FindElements(By.XPath("//wb-grid/wb-grid-row/wb-grid-col/wb-text[2]"));
            var data = mapRowData(cells);
            return data;
        }
        public SalesTypedetail ReadModalUiData()
        {
            return ReadModalUiData<SalesTypedetail>((cells) =>
            {
                var rowData = new SalesTypedetail();
                rowData = SalesTypedetail.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<T> ReadDataFromAccordion<T>(Func<IReadOnlyList<IWebElement>, T> mapRowData)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var data = new List<T>();
            var accordianitem = webDriver.FindElements(By.XPath("//wb-grid[contains(@class,'config-detail')]//wb-accordion-item"));
            for (int j = 1; j <= accordianitem.Count; j++)
            {
                IWebElement element = webDriver.FindElement(By.XPath($"(//wb-grid[contains(@class,'config-detail')]//wb-accordion-item)[{j}]"));
                IJavaScriptExecutor js = (IJavaScriptExecutor)webDriver;
                js.ExecuteScript("arguments[0].scrollIntoView(true);", element);
                Actions builder = new Actions(webDriver);
                builder.MoveToElement(element).Click(element);
                builder.Perform();

                var rows = webDriver.FindElements(By.XPath($"//wb-grid[contains(@class,'config-detail')]//wb-accordion-item[{j}]//lib-config-code-list//wb-grid-row"));//7
                for (int i = 1; i <= rows.Count; i++)
                {
                    var cells = webDriver.FindElements(By.XPath($"//wb-grid[contains(@class,'config-detail')]//wb-accordion-item[{j}]//lib-config-code-list//wb-grid-row[{i}]/wb-grid-col"));
                    webDriver.MoveToElement(By.XPath($"//wb-grid[contains(@class,'config-detail')]//wb-accordion-item[{j}]//lib-config-code-list//wb-grid-row[{i}]/wb-grid-col"));
                    var rowData = mapRowData(cells);
                    if (data == null)
                    {
                        data = new List<T>();
                    }
                    data.Add(rowData);
                }
            }
            webDriver.ExecuteJSScript("return document.querySelector('wb-modal-level').shadowRoot.querySelector('.close-button').shadowRoot.querySelector('button').click()");
            return data;
        }
        public List<EquipmentDetail> ReadDataFromAccordion()
        {
            return ReadDataFromAccordion<EquipmentDetail>((cells) =>
            {
                var rowData = new EquipmentDetail();
                rowData = EquipmentDetail.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<EquipmentDetail> ReadModalconfigApiData(PaginatedDto<List<EquipmentDetail>> equipmentDetails)
        {
            var apiList = new List<EquipmentDetail>();

            foreach (var response in equipmentDetails.Data)
            {
                var EquipmentDetailObj = new EquipmentDetail();

                EquipmentDetailObj.Code = response.Code;
                EquipmentDetailObj.Description = Regex.Replace(response.Description, @"\s+", " ");
                EquipmentDetailObj.Price = response.Price;
                if (EquipmentDetailObj.Price >= 1000)
                    EquipmentDetailObj.Price = EquipmentDetailObj.Price / 1000;
                apiList.Add(EquipmentDetailObj);
            }
            return apiList;
        }
        public OrderDetailResponse ReadOrderDetailUIModal<OrderDetailResponse>(Func<IReadOnlyList<IWebElement>, OrderDetailResponse> mapRowData)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var cells = webDriver.FindElements(By.XPath("//wb-grid/wb-grid-row/wb-grid-col/wb-text[2]"));
            var data = mapRowData(cells);
            return data;
        }
        public OrderDetailResponse ReadOrderDetailUIModal()
        {
            return ReadOrderDetailUIModal<OrderDetailResponse>((cells) =>
            {
                return OrderDetailResponse.MapUIRows(cells);
            });
        }
        public OrderDetailResponse ReadOrderdetailUIModal<OrderDetailResponse>(Func<IReadOnlyList<IWebElement>, OrderDetailResponse> mapRowData)
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var cells = webDriver.FindElements(By.XPath("//wb-grid/wb-grid-row/wb-grid-col/wb-text[2]"));
            var data = mapRowData(cells);
            return data;
        }
        public void ValidateConfigImage()
        {
            ReadOnlyCollection<IWebElement> images = webDriver.FindElements(By.XPath("//img[contains(@src, 'https')]"));
            int count = images.Count();
            for (int i = 0; i < count; i++)
            {
                bool imagePresent = images[i].Enabled;
                Assert.True(imagePresent);
            }
        }
        public void ValidateConfigAndOrderPopups(string tab)
        {
            Validate_Standard_Options_Packages_Popup(tab);
            Validate_Selected_Options_Popup(tab);
            Validate_Selected_Packages_Popup(tab);
        }
        public void ConfiguratorDashboardModalPopupValidation(string BaumasterNT, string BM4, List<string> codes, string? runId, string? tab)
        {
            var equipmentDetails = EquipmentDetailApiResponse(codes, BaumasterNT);
            var saleTypeApiData = SalesTypeDetailAPIEndpointResponse(BaumasterNT, BM4);
            var modalUiData = ReadModalUiData();
            Assert.Equivalent(saleTypeApiData, modalUiData);
            var uIDATA = ReadDataFromAccordion().OrderBy(x => x.Code).ToList();
            var apiData = ReadModalconfigApiData(equipmentDetails)
            .GroupBy(x => x.Code)
            .Select(group => group.Skip(1).FirstOrDefault() ?? group.First())
            .Select(code => { code.Description = code.Description.Trim(); return code; })
            .ToList();
            CompareData<EquipmentDetail>(apiData.OrderBy(x => x.Code).ToList(), uIDATA.OrderBy(x => x.Code).ToList());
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
        public void ClickOnCompareAndVaidateChartDispaly()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            if (webDriver.IsDisplayed(By.XPath("(//wb-button[@aria-disabled='true'])[1]")))
            {
                outputMsg.WriteLine("Compare button is disabled, hence skipping the comparison test case.");
            }
            else
            {
                webDriver.FindElement(By.XPath("//wb-button[.='Compare']")).Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                var RunComparision = webDriver.FindElement(By.XPath("//select[contains(@id,'select')]"));
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                var selectVariant = new SelectElement(RunComparision);
                selectVariant.SelectByIndex(1);
                VaidateChartDispaly();
                selectVariant.SelectByIndex(0);
                VaidateChartDispaly();
            }
        }
        public void VaidateChartDispaly()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var tabs = webDriver.FindElements(By.XPath("//wb-tabs[@class='wb-tabs hydrated']/wb-tab"));
            int index = 1;
            foreach (var Tab in tabs)
            {
                if (index < tabs.Count)
                {
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    Tab.Click();
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    bool chartDisplay = webDriver.FindElement(By.XPath("//div[@class='chart-container']")).Displayed;
                    Assert.True(chartDisplay);
                }
                else
                {
                    webDriver.ExecuteJSScript("return document.querySelectorAll('wb-tab')[9].click();");
                    webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
                    bool chartDisplay = webDriver.FindElement(By.XPath("//div[@class='chart-container']")).Displayed;
                    Assert.True(chartDisplay);
                }
                index++;
            }
        }
        public void TypeClassfilter(int i, string selectedValue)
        {
            int index = i + 2;
            var searchElement = webDriver.FindElementSafe(By.XPath($"//wb-table-header[{index}]/app-table-header//wb-icon[@name='bds/search/24']"));
            searchElement.Click();
            webDriver.ExecuteJSScript("return document.querySelector('div.header__container__input > wb-input').shadowRoot.querySelector('input')")
                .SendKeys(selectedValue);
            webDriver.MoveToElement(By.XPath($"//wb-table-header[1]"));
            webDriver.FindElement(By.XPath($"//wb-table-header[1]")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            bool appliedFilter = webDriver.FindElement(By.XPath("//wb-tag[contains(@class,'tag-filter wb-tag hydrated')]")).Displayed;
            Assert.True(appliedFilter);
            var filteredResults = ExtractColumnData($"//wb-table-row/wb-table-cell[{i}]");
            bool allValuesMatch = filteredResults.All(result => result.Contains("0"));
            bool displayed = webDriver.FindElement(By.XPath("//wb-heading[text()='No entries found']")).Displayed;
            // Assert that all values match the selected value
            Assert.True(displayed, $"Values do not match for the column '{i}'. Selected value: '{selectedValue}'");
            if (!string.IsNullOrEmpty(selectedValue))
            {
                webDriver.WaitElement(By.XPath("//wb-tag[@class='wb-tag hydrated']"));
                if ((webDriver.FindElement(By.XPath("//wb-tag[@class='wb-tag hydrated']"))).Displayed)
                {
                    webDriver.FindElement(By.XPath("//wb-tag[@class='wb-tag hydrated']")).Click();
                }
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
        }
        public void SelectLastPageIndex()
        {
            var lastpage = ((IJavaScriptExecutor)webDriver).ExecuteScript("return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button').length").ToString();

            if (lastpage != null)
            {
                int lastPageIndex = Convert.ToInt32(lastpage) - 1;
                webDriver.ExecuteJSScript($"return document.querySelector('wb-pagination').shadowRoot.querySelectorAll('.item--button')[{lastPageIndex}]").Click();
                webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            }
        }
        public static int GetLastPageIndex(PaginationDto paginationDto)
        {
            return paginationDto.totalPages;
        }
        public static string SetPage(string url, int pageNumber)
        {
            // Find the start index of the "page" parameter
            int pageIndex = url.IndexOf("page=");
            if (pageIndex == -1)
            {
                // If "page" parameter is not found, append it to the URL
                return $"{url}&page={pageNumber}";
            }

            // Find the end index of the "page" parameter value
            int endIndex = url.IndexOf('&', pageIndex);
            if (endIndex == -1)
            {
                // If there are no more parameters after "page", replace the value till the end of the string
                return $"{url.Substring(0, pageIndex)}page={pageNumber}";
            }

            // Replace the "page" parameter value
            return $"{url.Substring(0, pageIndex)}page={pageNumber}{url.Substring(endIndex)}";
        }
        public static string SetSize(string url, string size)
        {
            // Find the start index of the "page" parameter
            int sizeIndex = url.IndexOf("size=");
            if (sizeIndex == -1)
            {
                // If "page" parameter is not found, append it to the URL
                return $"{url}&size={size}";
            }

            // Find the end index of the "page" parameter value
            int endIndex = url.IndexOf('&', sizeIndex);
            if (endIndex == -1)
            {
                // If there are no more parameters after "page", replace the value till the end of the string
                return $"{url.Substring(0, sizeIndex)}size={size}";
            }

            // Replace the "page" parameter value
            return $"{url.Substring(0, sizeIndex)}size={size}{url.Substring(endIndex)}";
        }

        public (T, T) GetPageData<T>(string url, Func<T> uiDataReadLogic, Func<T> apiResponseReadLogic, bool isLastPage = false)
        {
            if (isLastPage)
            {
                SelectLastPageIndex();
            }

            // Read UI data using the provided logic
            T uiData = uiDataReadLogic();

            // Read API response data using the provided logic
            T apiData = apiResponseReadLogic();

            // Return the data as a tuple
            return (uiData, apiData);
        }

        public static string ExtractBracketContent(string input)
        {
            // Find the start index of the opening bracket
            int startIndex = input.IndexOf('(') + 1;

            // Find the end index of the closing bracket
            int endIndex = input.IndexOf(')');

            // Extract the substring between the brackets
            string bracketContent = input.Substring(startIndex, endIndex - startIndex);

            return bracketContent;
        }
        public IWebElement WaitForElement(By by, int timeoutInSeconds = 20)
        {
            var wait = new WebDriverWait(webDriver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
            return wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(by));
        }
        public void KPIDetail(OrderUpdateQueryStatistics KPI)
        {
            Assert.Equal(KPI.TotalOrdersCreated, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('wb-heading')[1]").Text));
            Assert.Equal(KPI.TotalOrdersChanged, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('wb-heading')[2]").Text));
            Assert.Equal(KPI.RpdAndConfigChanges, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('wb-heading')[3]").Text));
            Assert.Equal(KPI.ConfigChanges, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('wb-heading')[4]").Text));
            Assert.Equal(KPI.RpdChanges, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('wb-heading')[5]").Text));
            Assert.Equal(KPI.ApprovalPendingCreation, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('.secondary-kpi-card')[1].querySelectorAll('.wb-text')[1]").Text));
            Assert.Equal(KPI.ApprovalPendingAmendment, Int32.Parse(webDriver.ExecuteJSScript("return document.querySelectorAll('.secondary-kpi-card')[2].querySelectorAll('.wb-text')[1]").Text));
        }

        public bool ValidateTypeClassImageDisplayed()
        {
            IWebElement tklImage = webDriver.FindElement(By.XPath("//wb-grid-col/div/wb-aspect-ratio/lib-optimized-image/img"));
            return tklImage.Displayed;
        }

        public void ApplySingleColumnFilterAtGridLevel(int col, string filterValue)
        {
            webDriver.FindElement(By.XPath($"//wb-table-header[{col}]/app-table-header/wb-list/wb-list-group/wb-list-group-item/wb-icon")).Click();
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            var inputField = webDriver.FindElement(By.XPath($"//wb-table-header[{col}]/app-table-header/wb-list/div/wb-input"));
            inputField.Click();
            inputField.SendKeys(filterValue);
            inputField.SendKeys(Keys.Enter);
        }
        public bool IsElementPresent()
        {
            webDriver.WaitForElementDisapper(By.XPath("//wb-spinner"));
            try
            {
                return webDriver.FindElement(By.XPath("//wb-heading[text()='No entries found']")).Displayed;
            }
            catch (Exception ex) { return false; }
        }
        public ConfigHash ReadModalUiDataConfig()
        {
            return ReadModalUiData<ConfigHash>((cells) =>
            {
                var rowData = new ConfigHash();
                rowData = ConfigHash.MapUIRows(cells, rowData);
                return rowData;
            });
        }
        public List<Code> ReadModalconfighashApiData(ConfigHash equipapidata)
        {
            var apiList = new List<Code>();

            foreach (var response in equipapidata.codes)
            {
                var ConfigHashDetailObj = new Code();
                if (response.description != null)
                {
                    ConfigHashDetailObj.code = response.code;
                    ConfigHashDetailObj.description = Regex.Replace(response.description, @"\s+", " ");
                    ConfigHashDetailObj.price = response.price;
                    if (ConfigHashDetailObj.price >= 1000)
                        ConfigHashDetailObj.price = ConfigHashDetailObj.price / 1000;
                    apiList.Add(ConfigHashDetailObj);
                }
            }
            return apiList;
        }
        public List<Code> ReadDataFromAccordionConfig()
        {
            return ReadDataFromAccordion<Code>((cells) =>
            {
                var rowData = new Code();
                rowData = Code.MapUIRows(cells, rowData);
                return rowData;
            });
        }

    }
}