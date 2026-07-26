using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestUtilities.Helpers;
using MB.Co.UIRegressionTestUtilities.Models;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.Transactions;
namespace MB.Co.UIRegressionTestSuite.Tests
{
    public static class Endpoints
    {
        public const string configStockStandardUrl = "/markets/{marketId}/stock-standard/?&pageIndex=0&pageSize=10&variantId={variantId}";
        public const string CodeGroupingControlTableUrl = "/markets/{marketId}/control-tables/code-group?pageSize=10&pageIndex=0&direction=asc&sort=Id";

        public static string EndPoints(string marketId, string? key = null, string? runId = null, string? Typeclass = null, string? BM4 = null, string? runtype = null)
        {
            Dictionary<string, string> Map = new Dictionary<string, string>() {
      {"BaumusterControlTable", $"/ps-baumuster?market={marketId}&pageIndex=0&direction=asc&sort=Id&additionalProp1=string&additionalProp2=string&additionalProp3=string" },
{"CodeControlTable", $"/ps-code?market={marketId}&pageIndex=0&direction=asc&sort=Id&additionalProp1=string&additionalProp2=string&additionalProp3=string" },
{"VehicleUsageIdentifierControlTable", $"/meta/markets/{marketId}/control-tables/vehicle-usage-identifier?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"VehicleUsageDistributionControlTable", $"/meta/markets/{marketId}/control-tables/vehicle-usage-distribution?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"CodeIncludeExcludeControlTable", $"/meta/markets/{marketId}/control-tables/code-include-exclude?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"CodeGroupControlTable", $"/meta/markets/{marketId}/control-tables/code-group?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"TopDownNtMixControlTable", $"/meta/markets/{marketId}/control-tables/top-down-nt-mix?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"StockOriginDistributionControlTable", $"/meta/markets/{marketId}/control-tables/stock-origin-distribution?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"SpecialEditionIdentifierControlTable", $"/meta/markets/{marketId}/control-tables/special-edition-identifier?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"P/S Baumuster", $"/ps-baumuster?market={marketId}&pageSize=10&pageIndex=0&direction=asc&sort=Id"},
{"P/S Code", $"/ps-code?market={marketId}&pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"VehicleUsageIdentifier", $"/markets/{marketId}/control-tables/vehicle-usage-identifier?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"VehicleUsageDistribution", $"/markets/{marketId}/control-tables/vehicle-usage-distribution?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"CodeIncludeExclude", $"/markets/{marketId}/control-tables/code-include-exclude?pageSize=10&pageIndex=0&direction=asc&sort=Id"},
{"SpecialEditionIdentifier", $"/markets/{marketId}/control-tables/special-edition-identifier?pageSize=10&pageIndex=0&direction=asc&sort=Id"},
{"TopDownNtMix", $"/markets/{marketId}/control-tables/top-down-nt-mix?pageSize=10&pageIndex=0&direction=asc&sort=Id"},
{"CodeGroup", $"/markets/{marketId}/control-tables/code-group?pageSize=10&pageIndex=0&direction=asc&sort=Id"},
{"StockOriginDistribution", $"/markets/{marketId}/control-tables/stock-origin-distribution?pageSize=10&pageIndex=0&direction=asc&sort=Id" },
{"Vehicle Configurator", $"/markets/{marketId}/runs?runType={runtype}&pageIndex=0&pageSize=10&ascending=false"},
{"Distribution Calculator", $"/markets/{marketId}/runs?runType={runtype}&pageIndex=0&pageSize=10&ascending=false" },
{"Orders Considered", $"/markets/{marketId}/runs/{runId}/orders?sort=CommissionId&ascending=true&pageSize=10&pageIndex=0" },
{"Configurations Suggestions", $"/markets/{marketId}/runs/{runId}/configurations?pageSize=10&pageIndex=0&ascending=false"},
{"Order Amendment", $"/orchestrator/transactions/search-transactions?MarketId={marketId}&ChangeType=Amendment&orderBy=LoadingTimestamp&orderByDirection=Desc&pageIndex=0&pageSize=10&api-version=1"},
{"Vechiledata", $"api/vm/ingestion-status?marketId={marketId}" },
{"plannedtakerates", $"api/planned-takerates/ingestion-status?api-version=2022-05-31&pageIndex=0&pageSize=30&marketId={marketId}" },
{"Capacity Management",$"api/order-processor/order-identifier/affected-base-model?ProductGroup=Cars&MarketId={marketId}&ModelTypeClass={BM4}&ascending=false&pageIndex=0&pageSize=10&api-version=1" },
{"Created Order", $"/orchestrator/transactions/search-transactions?MarketId={marketId}&ChangeType=Creation&orderBy=LoadingTimestamp&orderByDirection=Desc&pageIndex=0&pageSize=10&api-version=1"},
{"OrderDetails",$"/orders/{runId}?api-version=2022-05-31" },
{"Equipment_Configuration",$"/equipments?api-version=2022-05-31&nationalTypes={runId}"},
{"Sales_Types",$"/sales-types?marketId={marketId}&bm4={Typeclass}&language=en&nationalTypes={runId}&isValid=true&pageIndex=0&pageSize=10&api-version=3.0" },
{"ApprovalCO",$"/orchestrator/transactions/search-transactions?marketId={marketId}&changeType=Creation&approvalStatus=Pending&pageIndex=0&pageSize=10&orderBy=LoadingTimestamp&orderByDirection=asc" },
{"IDRVan",$"/orchestrator/transactions/search-transactions?marketId={marketId}&changeType=Creation&latestIdr=yes&idrPageFlag=true&pageIndex=0&pageSize=10&orderBy=LoadingTimestamp&orderByDirection=asc" }
      };
            if (Map.TryGetValue(key, out string? url))
                return url;
            return string.Empty;
        }

        public static Dictionary<string, Func<string, PaginationDto>> ResponseDto = new Dictionary<string, Func<string, PaginationDto>>()
    {
      {"P/S Baumuster", PaginationHelper.GetTotalCountsAndPages<PSBaumuster>},
      {"P/S Code", PaginationHelper.GetTotalCountsAndPages<PSCode>},
      {"Vehicle Usage Identifier", PaginationHelper.GetTotalCountsAndPages<VehicleUsageIdentifier>},
      {"Vehicle Usage Distribution", PaginationHelper.GetTotalCountsAndPages<VehicleUsageDistribution>},
      {"Include Exclude Codes", PaginationHelper.GetTotalCountsAndPages<CodeIncludeExclude>},
      {"Special Edition Identifier", PaginationHelper.GetTotalCountsAndPages<SpecialEditionIdentifier>},
      {"Top Down NT Mix", PaginationHelper.GetTotalCountsAndPages<TopDownNtMix>},
      {"Code Group", PaginationHelper.GetTotalCountsAndPages<CodeGroup>},
      {"Stock Origin Distribution", PaginationHelper.GetTotalCountsAndPages<StockOriginDistribution>},
      {"Vehicle Configurator",PaginationHelper.GetTotalCountsAndPages<StatisticalRuns>},
      {"Distribution Calculator",PaginationHelper.GetTotalCountsAndPages<StatisticalRuns> },
            {"Orders Considered", PaginationHelper.GetTotalCountsAndPages<Orders>},
      {"Configurations Suggestions",PaginationHelper.GetTotalCountsAndPages<Configuration> },
      {"Order Amendment" ,PaginationHelper.GetTotalCountsAndPages<OrderAmendment>},
      {"ct_sei", PaginationHelper.GetTotalCountsAndPages<SpecialEditionIdentifier> },
      {"Created Order" ,PaginationHelper.GetTotalCountsAndPages<OrderAmendment>},
    };
    }
}