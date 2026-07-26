using System.Text;
using System.Threading.Tasks;
namespace MB.Co.UIRegressionTestSuite.Constants
{
    public class ApiEndpoints
    {
        public static string ConfigDashboardVcDcEndpoint = "/markets/{market}/runs?&runType={runType}&pageIndex=0&pageSize=10&typeClass={typeClass}";
        public static string ConfigSuggestionsEndpoint = "/markets/{market}/runs/{runId}/configurations?&pageIndex=0&pageSize=10&sort=rank&ascending=true";
        public static string OrdersConsideredEndpoint = "/markets/{market}/runs/{runId}/orders?&pageIndex=0&pageSize=10&commissionId&ascending=true";
        public static string DataIngestion = "/{path}?marketId={market}";
        public static string ProcessingDashboardPostEndpoint = "/orchestrator/transactions/search-transactions?MarketId={market}&api-version=2022-05-31&ChangeType={type}";
        public static string ActionRequired = "/component-errors?Market={market}&api-version=2022-05-31&pageIndex=0&pageSize=10&orderBy=ErrorTimestamp&orderByDirection=Desc";
        public static string CapacityCheckResolver = "/child-component-runs/latest?componentType=CapacityCheckResolver&productGroup={product}&marketId={market}&pageIndex=0&api-version=1.0";
        public static string VolumeChangeProcessor = "/child-component-runs/latest?componentType=OrderCreation&productGroup={product}&marketId={market}";
        public static string ManualProcessor = "/orchestrator/transactions/source/Manual?From={currentdate}&marketId={market}";
        public static string VolumeChangeResolver = "/child-component-runs/latest?componentType=VolumeChangeResolver&productGroup={product}&marketId={market}";
        public static string DemandChangeResolver = "/child-component-run/latest?componentType=DemandChangeResolver&pageIndex=0&marketId={market}&api-version=1.0";
        public static string ConfigurationID = "/markets/{market}/runs/{runId}/configurations?&pageIndex=0&pageSize=10&sort=rank&ascending=true&configurationId={ExternalRunID}";
        public static string TypeClassApprovalCreation = "/orchestrator/transactions/search-transactions?MarketId={market}&api-version=2022-05-31&ChangeType={ChangeType}&pageIndex=0&pageSize=10&LatestIdr=yes&IdrPageFlag=true&orderBy=LoadingTimestamp&orderByDirection=Asc";
        // Order Scheduler: Optimization Page
        public static string osRunsUrlForOsDate = "/api/dashboard/runs?page=0&size=10&osRunDate=@osRunDate&version=1&plantId=@plantId";
        public static string orderDetailsUrl = "/api/dashboard/orders/@osRunId?version=1&osRunId=@osRunId&sort=orderDate,asc";
        public static string restrictionsUrl = "/api/dashboard/orders/@osRunId/weekly?version=1&osRunId=@osRunId&sort=startDate,asc";
        public static string unscheduledCodesUrl = "api/dashboard/orders/@runId/affected-orders?page=0&size=10&weekStart=@weekStart&weekEnd=@weekEnd&typeClass=@typeClass&version=1&osRunId=@runId";
        public static string affectedOrdersUrl = "api/dashboard/orders/@runId/affected-restrictions?page=0&size=10&weekStart=@weekStart&weekEnd=@weekEnd&version=1&osRunId=@runId";
        public static string orderTypeClassUrl = "api/dashboard/orders/@osRunId/type-classes?version=1&page=0&size=10";
        public static string TabIDREndpoint = "/orchestrator/transactions/search-transactions?MarketId={market}&api-version=2022-05-31&ChangeType={ChangeType}&pageIndex=0&pageSize=10&LatestIdr=yes&IdrPageFlag=true&orderBy=LoadingTimestamp&orderByDirection=Asc";
        //Capacity management
        public static string CapacityManagementEndpoint = "/order-identifier/affected-base-model?ProductGroup={product}&marketId={market}&modelTypeclass={BM4}&ascending=true&pageIndex=0&pageSize=10&api-version=1&mode=Shortage";
        //KPI End Point
        public static string KpiEndpoint = "/orchestrator/transactions/query-statistics?marketId={market}&api-version=2022-05-31";
        //part Shortage
        public static string PartShortage = "/order-identifier/affected-base-model?marketId={market}&modelTypeClass={BM4}&productGroup={product}&mode=Shortage&commissionNumber={CommissionNumber}";
        //Part Shortage Vti
        public static string PartShortageVti = "/orders/{CommissionNumber}?api-version=2022-05-31";
        //ComparisionView
        public static string ComparisionViewEndpoint = "/orders/{CommissionNumber}/changes?api-version=2022-05-31";
        public static string OrderAmendment = "/orchestrator/changes/{type}/config?api-version=1";
        public static string OrderCreation = "/orchestrator/changes/{type}?api-version=1";
        public static string ConfigHashID = "/ui/configuration-hash/?marketId={market}&configurationHash={ConfigurationID}&baumuster={Baumuster}&nst={NST}";

    }
}