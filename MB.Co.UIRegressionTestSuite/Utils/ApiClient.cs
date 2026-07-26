using MB.Co.UIRegressionTestSuite.Models;
using MB.Co.UIRegressionTestSuite.TestEnvironment;
using MB.Co.UIRegressionTestSuite.Tests;
using MB.Co.UIRegressionTestUtilities.Helpers;
using MB.Co.UIRegressionTestUtilities.Models;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json;


namespace MB.Co.UIRegressionTestSuite.Utils
{
    public class ApiClient
    {
        public static async Task<T> GetAsync<T>(string endpoint, string resource)
        {
            var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));

            return PaginationHelper.GetPaginatedDtoItems<T>(responseObj);
        }

        public static async Task<PaginationDto> GetAsync(string endpoint, string controlTable, string resource)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));

            return Endpoints.ResponseDto[controlTable](responseObj);
        }

        public static async Task<PaginationDto> GetPaginationAsync(string endpoint, string resource)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));

            return PaginationHelper.GetTotalCountsAndPages<PaginationDto>(responseObj);
        }

        public static async Task<T> ReadApiAsync<T>(string endpoint, string resource)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));

            return PaginationHelper.ReadFromApi<T>(responseObj);
        }

        public static async Task<T> ReadPostAsync<T>(string endpoint, string resource, string transactionId)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var order = transactionId.Split(",");
            var responseObj = await HttpClientHelper.PostCallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"), order);

            return PaginationHelper.ReadFromApi<T>(responseObj);
        }

        public static PaginationDto PostAsync(string endpoint, string controlTable, string resource, string transactionId)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var order = transactionId.Split(",");
            var responseObj = HttpClientHelper.PostCallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"), order);

            return Endpoints.ResponseDto[controlTable](responseObj.Result);
        }

        public static async Task<List<string>?> GetTransactionId(string endpoint, string controlTable, string resource, bool manual = false)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));
            try
            {
                var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
               , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
               , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
               , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
               , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));

                if (responseObj == null || responseObj == string.Empty)
                    return new List<string>();
                if (manual)
                {
                    var Manual = JsonSerializer.Deserialize<List<string>>(responseObj);
                    return new List<string>(Manual);
                }
                var abc = JsonSerializer.Deserialize<PaginatedDto<List<DCPdataResponse>>>(responseObj);
                var transactionIDs = abc.Data.Select(x => x.transactionId).ToList();
                if (transactionIDs != null) { return transactionIDs; } else { return new List<string>(); }
            }
            catch { return new List<string>(); }
        }


        public static async Task<T> GetResponse<T>(string endpoint, string resource) where T : new()
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var responseObj = await HttpClientHelper.CallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"));
            if (responseObj == null || responseObj == string.Empty)

                return new T();
            return PaginationHelper.DeserializeResponse<T>(responseObj);
        }

        public static async Task<T> PostApiAsync<T>(string endpoint, string resource, string transactionId)
        {
            if (TestExecutionFixture.Configuration == null)
                throw new ArgumentNullException(nameof(TestExecutionFixture.Configuration));

            var order = transactionId.Split(",");
            var responseObj = await HttpClientHelper.PostCallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"), order);

            return PaginationHelper.ReadFromApi<T>(responseObj);
        }

        public static async Task Postasync(string endpoint, string controlTable, string resource, string? transactionId = null, object? s = null)
        {
            var responseObj = await HttpClientHelper.PostCallApiAsync(AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Resource")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Authority")
             , endpoint, AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientId")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "ClientSecret")
             , AppConfiguration.FromIConfiguration(TestExecutionFixture.Configuration, resource, "Scopes:0"), s);
        }
    }
}