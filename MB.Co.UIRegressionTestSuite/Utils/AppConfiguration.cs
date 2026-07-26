using Microsoft.Extensions.Configuration;

namespace MB.Co.UIRegressionTestSuite.Utils
{
    public class AppConfiguration
    {
        public static string FromIConfiguration(IConfiguration configuration, string section, string key)
        {
            return configuration.GetSection("AzureAd").GetSection(section).GetSection(key).Value ?? throw new NullReferenceException("Couldn't read section from config");
        }
    }
}