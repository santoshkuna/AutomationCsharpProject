using MB.Co.UIRegressionTestSuite.Pages;
using Newtonsoft.Json;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using static MB.Co.UIRegressionTestSuite.Models.TestModels.TestModels;
using MB.Co.UIRegressionTestSuite.Utils;
using Xunit.Abstractions;
using MB.Co.UIRegressionTestUtilities.Models;
using OpenQA.Selenium;
using MB.Co.UIRegressionTestSuite.Fixtures;
using MB.Co.UIRegressionTestSuite.Models.TestModels.CD;
using MB.Co.UIRegressionTestSuite.Constants;
using Xunit;

namespace MB.Co.UIRegressionTestSuite.Tests
{
    [CollectionDefinition("RegressionTestSuitCollection", DisableParallelization = true)]
    public class ConfiguratorDashboardTests : ConfiguratorDashboardPage
    {
        public ConfiguratorDashboardTests(ITestOutputHelper outputMsg) : base(outputMsg)
        {

        }
        #region TestData
        private static TestData LoadTestData()
        {
            var jsonData = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "DataSource", "ConfiguratorDashboard.json")));
            return JsonConvert.DeserializeObject<TestData>(jsonData);
        }

        public static IEnumerable<object[]> GetRowsPerPageData()
        {
            var records = LoadTestData().RowsPerPage;
            foreach (var record in records)
            {
                yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          , TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "cd-pagination")?.runtype ?? string.Empty) };
            }
        }
        public static IEnumerable<object[]> OrdersConsideredModals()
        {
            var records = LoadTestData().OrdersConsideredModals;
            foreach (var record in records)
            {
                yield return new object[] {
          record.Menu
          , record.Link
          , record.Tab
          , record.Resource
          };
            }
        }

        public static IEnumerable<object[]> GetSettingsData()
        {
            var records = LoadTestData().Settings;
            foreach (var record in records)
            {
                yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          )};
            }
        }

        public static IEnumerable<object[]> GetTriggerDateFilterData()
        {
            var records = LoadTestData().Filters;
            foreach (var record in records)
            {
                yield return new object[] {record.menu, record.link,
          TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "triggerdatefilters")?.TriggerDate ?? string.Empty};

            }

        }

        public static IEnumerable<object[]> GetVCRunDetailsData()
        {
            var records = LoadTestData().VCRunDetails.FindAll(x => x.Id == TestExecutionFixture.Market);
            foreach (var record in records)
            {
                yield return new object[] { record.Id, record.menu, record.link, record.tab, record.typeclass };
            }
        }
        public static IEnumerable<object[]> GetDCRunDetailsData()
        {
            var records = LoadTestData().DCRunDetails;
            foreach (var record in records)
            {
                yield return new object[] { record.menu, record.link, record.tab };
            }
        }
        public static IEnumerable<object[]> GetPaginationData()
        {
            var records = LoadTestData().Pagination;
            foreach (var record in records)
            {
                yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          , TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "cd-pagination")?.runtype ?? record.runtype??string.Empty) };
            }
        }
        public static IEnumerable<object[]> GetGlobalTypeClassFilterTestData()
        {
            var records = new List<GlobalTypeClassFilterModal>
      {
        new GlobalTypeClassFilterModal { ProductStream = "PC", RunType = "VC", TypeClass = "C118" },
        new GlobalTypeClassFilterModal { ProductStream = "PC", RunType = "DC", TypeClass = "C118" },
        new GlobalTypeClassFilterModal { ProductStream = "Vans", RunType = "VC_Vans", TypeClass = "F447 - eVito Tourer" },
        new GlobalTypeClassFilterModal { ProductStream = "Vans", RunType = "DC_Vans", TypeClass = "F447 - eVito Tourer" }
      };
            foreach (var record in records)
            {
                yield return new object[] { record };
            }
        }

        #endregion
        [Theory]
        [MemberData(nameof(GetGlobalTypeClassFilterTestData))]
        public void ConfiguratorDashboard_GlobalTypeClasslDropDown_DataValidation(GlobalTypeClassFilterModal testData)
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            DataValidationForGlobalTklDropDown(testData.ProductStream, testData.TypeClass, testData.RunType);
        }
        [CustomFact]
        public void ConfiguratorDashboard_ConfigurationSuggestions_ApiDataValidation()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            GridDataValidationForConfigurationSuggestions();
            NavigateVCDCTab("Distribution Calculator");
            GridDataValidationForConfigurationSuggestions();
        }
        [CustomFact]
        public void ConfiguratorDashboard_OrdersConsidered_ApiDataValidation()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            GridDataValidationForOrdersConsidered();
        }


        [Theory]
        [MemberData(nameof(GetPaginationData))]
        public async void Pagination(PaginationRecord paginationData)
        {
            NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
            var RunID = SubLinkNavigation(paginationData.Tab);
            string endpoint = Endpoints.EndPoints(TestExecutionFixture.Market, paginationData.Controltable, RunID.ToString(), null, null, paginationData.runtype);
            var pagination = await ApiClient.GetAsync(endpoint, paginationData.Controltable, paginationData.Resource);
            Pagination_Count(pagination);
        }

        [Theory]
        [MemberData(nameof(GetTriggerDateFilterData))]
        public void ConfiguratorDashboard_TriggerDates_Filter(string menu, string link, string triggerDate)
        {
            NavigateToMenuScreens(menu, link);
            SendTriggerDateKeys(triggerDate);
            Assert.True(IsTriggerDateFilterColumn(DateTime.Parse(triggerDate).ToString("dd/MM/yyyy")));//"01/06/2024"
        }

        [CustomFact]
        [MemberData(nameof(GetVCRunDetailsData))]
        public void ConfiguratorDashboard_VCRun_Details(string market, string menu, string link, string tab, string typeclass)
        {

            NavigateToMenuScreens(menu, link);
            ClickVcRunId();
            Assert.True(NavigateToTab(tab));
            datavalidation();
        }
        [CustomFact]
        [MemberData(nameof(GetDCRunDetailsData))]
        public void ConfiguratorDashboard_DCRun_Details(string menu, string link, string tab)
        {
            NavigateToMenuScreens(menu, link);
            NavigateVCDCTab("Distribution Calculator");
            ClickVcRunId();
            Assert.True(NavigateToTab(tab));
            datavalidation();
        }
        [Theory]
        [MemberData(nameof(GetRowsPerPageData))]
        public void Dashboard_RowsPerPage(PaginationRecord paginationData)
        {
            NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
            var RunID = SubLinkNavigation(paginationData.Tab);
            RowsPerPage(TestExecutionFixture.Market, paginationData.Tab, paginationData.Resource, RunID.ToString(), null, null, null, paginationData.runtype); ;
        }

        [Theory(Skip = "true")]
        [MemberData(nameof(GetSettingsData))]
        public void Settings(PaginationRecord paginationData)
        {

            NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
            SubLinkNavigation(paginationData.Tab);
            Settings_Feature();
        }

        [CustomFact]
        public void ConfiguratorDashboard_FiltersValidation()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            Assert.True(StatusDropDown() == 1);
            ClearAllFilter();
            OutPutDropDownFilter();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_SortingFunctionality()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_Sorting();
        }

        [CustomFact]
        public void ConfiguratorDashboard_DC_SortingFunctionality()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            DC_Sorting();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_ConfigurationsSuggestions_SortingFunctionality()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_ConfigurationsSuggestions_Sorting();
        }

        [CustomFact]
        public void ConfiguratorDashboard_DC_ConfigurationsSuggestions_SortingFunctionality()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            DC_ConfigurationsSuggestions_Sorting();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_FilteringFunctionality()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_Filtering();
        }

        [CustomFact]
        public void ConfiguratorDashboard_DC_FilteringFunctionality()
        {

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            DC_Filtering();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_ConfigurationsSuggestions_FilteringFunctionality()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_ConfigurationsSuggestions_Filtering();
        }

        [CustomFact]
        public void ConfiguratorDashboard_DC_ConfigurationsSuggestions_FilteringFunctionality()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            DC_ConfigurationsSuggestions_Filtering();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_OrdersConsidered_SortingFunctionality()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_OrdersConsidered_Sorting();
        }

        [CustomFact]
        public void ConfiguratorDashboard_VC_OrdersConsidered_FilteringFunctionality()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_OrdersConsidered_Filtering();
        }

        [CustomFact]
        public void ConfigVcCodeShare()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            ClickVcRunId();
            Assert.True(codeShares());
        }

        [CustomFact]
        public void ConfigDcCodeShare()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            ClickVcRunId();
            Assert.True(codeShares());
        }

        [CustomFact]
        public void VC_DC_ExportRun()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            VC_DC_Export("VC", 2);

            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            VC_DC_Export("DC", 1);
        }

        [CustomFact]
        public void ConfigurationDashboard_StockStandardValidation()
        {
            NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
            NavigateVCDCTab("Distribution Calculator");
            SearchandClickForFinishedStatus();
            string variant = ReadVariantFromGrid();
            ClickDcRunId();
            NavigateVCDCTab("Stock Standards");
            CompareStockStandardData(variant);
        }
        [Theory]
        [MemberData(nameof(OrdersConsideredModals))]
        public void ConfigurationSuggestionsOrdersConsideredModalPopupValidationTest(string menu, string link, string tab, string resource)
        {
            NavigateToMenuScreens(menu, link);
            string runId = SubLinkNavigation(tab);
            if (!tab.Equals("Orders Considered"))
            {
                List<string> codes = ConfigurationDetailApiResponse(resource, runId, tab);
                var item = ClickonConfigurationID(tab);
                ConfiguratorDashboardModalPopupValidation(item.Item1, item.Item2, codes, runId, tab);
            }
            else
                ValidateConfigAndOrderPopups(tab);
        }

        [CustomFact]
        [MemberData(nameof(GetVCRunDetailsData))]
        public void VCDCComparisionTest(string market, string menu, string link, string tab, string typeclass)
        {
            NavigateToMenuScreens(menu, link);
            EnterAndSearchTypeClass(typeclass);
            ClickOnCompareAndVaidateChartDispaly();
        }
        [Custusing MB.Co.UIRegressionTestSuite.Pages;
using Newtonsoft.Json;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using static MB.Co.UIRegressionTestSuite.Models.TestModels.TestModels;
using MB.Co.UIRegressionTestSuite.Utils;
using Xunit.Abstractions;
using MB.Co.UIRegressionTestUtilities.Models;
using OpenQA.Selenium;
using MB.Co.UIRegressionTestSuite.Fixtures;
using MB.Co.UIRegressionTestSuite.Models.TestModels.CD;

namespace MB.Co.UIRegressionTestSuite.Tests
    {
        [CollectionDefinition("RegressionTestSuitCollection", DisableParallelization = true)]
        public class ConfiguratorDashboardTests : ConfiguratorDashboardPage
        {
            public ConfiguratorDashboardTests(ITestOutputHelper outputMsg) : base(outputMsg)
            {

            }
            #region TestData
            private static TestData LoadTestData()
            {
                var jsonData = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName, "DataSource", "ConfiguratorDashboard.json")));
                return JsonConvert.DeserializeObject<TestData>(jsonData);
            }

            public static IEnumerable<object[]> GetRowsPerPageData()
            {
                var records = LoadTestData().RowsPerPage;
                foreach (var record in records)
                {
                    yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          , TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "cd-pagination")?.runtype ?? string.Empty) };
                }
            }
            public static IEnumerable<object[]> OrdersConsideredModals()
            {
                var records = LoadTestData().OrdersConsideredModals;
                foreach (var record in records)
                {
                    yield return new object[] {
          record.Menu
          , record.Link
          , record.Tab
          , record.Resource
          };
                }
            }

            public static IEnumerable<object[]> GetSettingsData()
            {
                var records = LoadTestData().Settings;
                foreach (var record in records)
                {
                    yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          )};
                }
            }

            public static IEnumerable<object[]> GetTriggerDateFilterData()
            {
                var records = LoadTestData().Filters;
                foreach (var record in records)
                {
                    yield return new object[] {record.menu, record.link,
          TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "triggerdatefilters")?.TriggerDate ?? string.Empty};

                }

            }

            public static IEnumerable<object[]> GetVCRunDetailsData()
            {
                var records = LoadTestData().VCRunDetails.FindAll(x => x.Id == TestExecutionFixture.Market);
                foreach (var record in records)
                {
                    yield return new object[] { record.Id, record.menu, record.link, record.tab, record.typeclass };
                }
            }
            public static IEnumerable<object[]> GetDCRunDetailsData()
            {
                var records = LoadTestData().DCRunDetails;
                foreach (var record in records)
                {
                    yield return new object[] { record.menu, record.link, record.tab };
                }
            }
            public static IEnumerable<object[]> GetPaginationData()
            {
                var records = LoadTestData().Pagination;
                foreach (var record in records)
                {
                    yield return new object[] { new PaginationRecord(
          record.Id
          , record.Controltable
          , record.Resource
          , record.Menu
          , record.Link
          , record.Tab
          , TestExecutionFixture.TestData.FirstOrDefault(x => x.Id == record.Id && x.Scenario == "cd-pagination")?.runtype ?? record.runtype??string.Empty) };
                }
            }
            public static IEnumerable<object[]> GetGlobalTypeClassFilterTestData()
            {
                var records = new List<GlobalTypeClassFilterModal>
      {
        new GlobalTypeClassFilterModal { ProductStream = "PC", RunType = "VC", TypeClass = "C118" },
        new GlobalTypeClassFilterModal { ProductStream = "PC", RunType = "DC", TypeClass = "C118" },
        new GlobalTypeClassFilterModal { ProductStream = "Vans", RunType = "VC_Vans", TypeClass = "F447 - eVito Tourer" },
        new GlobalTypeClassFilterModal { ProductStream = "Vans", RunType = "DC_Vans", TypeClass = "F447 - eVito Tourer" }
      };
                foreach (var record in records)
                {
                    yield return new object[] { record };
                }
            }

            #endregion
            [Theory]
            [MemberData(nameof(GetGlobalTypeClassFilterTestData))]
            public void ConfiguratorDashboard_GlobalTypeClasslDropDown_DataValidation(GlobalTypeClassFilterModal testData)
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                DataValidationForGlobalTklDropDown(testData.ProductStream, testData.TypeClass, testData.RunType);
            }
            [CustomFact]
            public void ConfiguratorDashboard_ConfigurationSuggestions_ApiDataValidation()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                GridDataValidationForConfigurationSuggestions();
                NavigateVCDCTab("Distribution Calculator");
                GridDataValidationForConfigurationSuggestions();
            }
            [CustomFact]
            public void ConfiguratorDashboard_OrdersConsidered_ApiDataValidation()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                GridDataValidationForOrdersConsidered();
            }


            [Theory]
            [MemberData(nameof(GetPaginationData))]
            public async void Pagination(PaginationRecord paginationData)
            {
                NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
                var RunID = SubLinkNavigation(paginationData.Tab);
                string endpoint = Endpoints.EndPoints(TestExecutionFixture.Market, paginationData.Controltable, RunID.ToString(), null, null, paginationData.runtype);
                var pagination = await ApiClient.GetAsync(endpoint, paginationData.Controltable, paginationData.Resource);
                Pagination_Count(pagination);
            }

            [Theory]
            [MemberData(nameof(GetTriggerDateFilterData))]
            public void ConfiguratorDashboard_TriggerDates_Filter(string menu, string link, string triggerDate)
            {
                NavigateToMenuScreens(menu, link);
                SendTriggerDateKeys(triggerDate);
                Assert.True(IsTriggerDateFilterColumn(DateTime.Parse(triggerDate).ToString("dd/MM/yyyy")));//"01/06/2024"
            }

            [CustomFact]
            [MemberData(nameof(GetVCRunDetailsData))]
            public void ConfiguratorDashboard_VCRun_Details(string market, string menu, string link, string tab, string typeclass)
            {

                NavigateToMenuScreens(menu, link);
                ClickVcRunId();
                Assert.True(NavigateToTab(tab));
                datavalidation();
            }
            [CustomFact]
            [MemberData(nameof(GetDCRunDetailsData))]
            public void ConfiguratorDashboard_DCRun_Details(string menu, string link, string tab)
            {
                NavigateToMenuScreens(menu, link);
                NavigateVCDCTab("Distribution Calculator");
                ClickVcRunId();
                Assert.True(NavigateToTab(tab));
                datavalidation();
            }
            [Theory]
            [MemberData(nameof(GetRowsPerPageData))]
            public void Dashboard_RowsPerPage(PaginationRecord paginationData)
            {
                NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
                var RunID = SubLinkNavigation(paginationData.Tab);
                RowsPerPage(TestExecutionFixture.Market, paginationData.Tab, paginationData.Resource, RunID.ToString(), null, null, null, paginationData.runtype); ;
            }

            [Theory(Skip = "true")]
            [MemberData(nameof(GetSettingsData))]
            public void Settings(PaginationRecord paginationData)
            {

                NavigateToMenuScreens(paginationData.Menu, paginationData.Link);
                SubLinkNavigation(paginationData.Tab);
                Settings_Feature();
            }

            [CustomFact]
            public void ConfiguratorDashboard_FiltersValidation()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                Assert.True(StatusDropDown() == 1);
                ClearAllFilter();
                OutPutDropDownFilter();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_SortingFunctionality()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_Sorting();
            }

            [CustomFact]
            public void ConfiguratorDashboard_DC_SortingFunctionality()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                DC_Sorting();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_ConfigurationsSuggestions_SortingFunctionality()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_ConfigurationsSuggestions_Sorting();
            }

            [CustomFact]
            public void ConfiguratorDashboard_DC_ConfigurationsSuggestions_SortingFunctionality()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                DC_ConfigurationsSuggestions_Sorting();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_FilteringFunctionality()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_Filtering();
            }

            [CustomFact]
            public void ConfiguratorDashboard_DC_FilteringFunctionality()
            {

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                DC_Filtering();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_ConfigurationsSuggestions_FilteringFunctionality()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_ConfigurationsSuggestions_Filtering();
            }

            [CustomFact]
            public void ConfiguratorDashboard_DC_ConfigurationsSuggestions_FilteringFunctionality()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                DC_ConfigurationsSuggestions_Filtering();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_OrdersConsidered_SortingFunctionality()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_OrdersConsidered_Sorting();
            }

            [CustomFact]
            public void ConfiguratorDashboard_VC_OrdersConsidered_FilteringFunctionality()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_OrdersConsidered_Filtering();
            }

            [CustomFact]
            public void ConfigVcCodeShare()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                ClickVcRunId();
                Assert.True(codeShares());
            }

            [CustomFact]
            public void ConfigDcCodeShare()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                ClickVcRunId();
                Assert.True(codeShares());
            }

            [CustomFact]
            public void VC_DC_ExportRun()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                VC_DC_Export("VC", 2);

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                VC_DC_Export("DC", 1);
            }

            [CustomFact]
            public void ConfigurationDashboard_StockStandardValidation()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                NavigateVCDCTab("Distribution Calculator");
                SearchandClickForFinishedStatus();
                string variant = ReadVariantFromGrid();
                ClickDcRunId();
                NavigateVCDCTab("Stock Standards");
                CompareStockStandardData(variant);
            }
            [Theory]
            [MemberData(nameof(OrdersConsideredModals))]
            public void ConfigurationSuggestionsOrdersConsideredModalPopupValidationTest(string menu, string link, string tab, string resource)
            {
                NavigateToMenuScreens(menu, link);
                string runId = SubLinkNavigation(tab);
                if (!tab.Equals("Orders Considered"))
                {
                    List<string> codes = ConfigurationDetailApiResponse(resource, runId, tab);
                    var item = ClickonConfigurationID(tab);
                    ConfiguratorDashboardModalPopupValidation(item.Item1, item.Item2, codes, runId, tab);
                }
                else
                    ValidateConfigAndOrderPopups(tab);
            }

            [CustomFact]
            [MemberData(nameof(GetVCRunDetailsData))]
            public void VCDCComparisionTest(string market, string menu, string link, string tab, string typeclass)
            {
                NavigateToMenuScreens(menu, link);
                EnterAndSearchTypeClass(typeclass);
                ClickOnCompareAndVaidateChartDispaly();
            }
            [CustomFact]
            public void VC_DC_ExcelValidation()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                string vcRunId = VC_DC_Export("VC", 2);
                ClickOn_ExportAll("VC");
                ExcelExportThroughUIAndAPIAssertTest("VC", vcRunId);

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                string dcRunId = VC_DC_Export("DC", 1);
                ClickOn_ExportAll("DC");
                ExcelExportThroughUIAndAPIAssertTest("DC", dcRunId);
            }


            [CustomFact]
            public void VC_DC_ExcelValidation1()
            {
                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                string vcRunId = VC_DC_Export("VC", 2);
                ClickOn_ExportAll("VC");
                ExcelExportThroughUIAndAPIAssertTest("VC", vcRunId);

                NavigateToMenuScreens("Planning and Forecasting", "Configurator Dashboard");
                string dcRunId = VC_DC_Export("DC", 1);
                ClickOn_ExportAll("DC");
                ExcelExportThroughUIAndAPIAssertTest("DC", dcRunId);
            }
        } }
}