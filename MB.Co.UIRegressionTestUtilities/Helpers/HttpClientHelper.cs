using MB.Co.UIRegressionTestUtilities.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace MB.Co.UIRegressionTestUtilities.Helpers
{
    public class HttpClientHelper
    {
        public static async Task<string> CallApiAsync(string baseUrl, string tokenUrl, string path, string clientId, string secret, string scope, int timeoutInSeconds = 100)
        {
            try
            {
                using (HttpClient httpclient = new HttpClient())
                {
                    // Set timeout
                    httpclient.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);

                    // Set base address of the token endpoint
                    httpclient.BaseAddress = new Uri(tokenUrl);

                    var requestData = new FormUrlEncodedContent(new[]
                    {
                        new KeyValuePair<string, string>("client_id", clientId),
                        new KeyValuePair<string, string>("client_secret", secret),
                        new KeyValuePair<string, string>("grant_type", "client_credentials"),
                        new KeyValuePair<string, string>("scope", scope)
                    });

                    HttpResponseMessage tokenResponse = await httpclient.PostAsync("", requestData);
                    tokenResponse.EnsureSuccessStatusCode();

                    var tokenData = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>();

                    using (HttpClient client = new HttpClient())
                    {
                        // Set timeout
                        client.Timeout = TimeSpan.FromSeconds(timeoutInSeconds);

                        client.BaseAddress = new Uri(baseUrl);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenData?.access_token);

                        HttpResponseMessage response = await client.GetAsync(path);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            return responseBody;
                        }
                        else
                        {
                            string errorResponse = await response.Content.ReadAsStringAsync();
                            return $"API call failed with status code {response.StatusCode}: {errorResponse}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public static async Task<string> PostCallApiAsync(string baseUrl, string tokenUrl, string path, string clientId, string secret, string scope, Object content)
        {
            try
            {
                using (HttpClient httpclient = new HttpClient())
                {
                    // Set base address of the token endpoint
                    httpclient.BaseAddress = new Uri(tokenUrl);

                    var requestData = new FormUrlEncodedContent(new[]
                             {
                     new KeyValuePair<string, string>("client_id", clientId),
                     new KeyValuePair<string, string>("client_secret", secret),
                     new KeyValuePair<string, string>("grant_type", "client_credentials"),
                     new KeyValuePair<string, string>("scope", scope)
                 });

                    HttpResponseMessage tokenResponse = await httpclient.PostAsync("", requestData);

                    tokenResponse.EnsureSuccessStatusCode();

                    var tokenData = await tokenResponse.Content.ReadFromJsonAsync<TokenResponse>();

                    using (HttpClient client = new HttpClient())
                    {
                        client.BaseAddress = new Uri(baseUrl);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenData?.access_token);
                        StringContent jsonbody = new StringContent(JsonSerializer.Serialize(content), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(path, jsonbody);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            return responseBody;
                        }
                        return string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
