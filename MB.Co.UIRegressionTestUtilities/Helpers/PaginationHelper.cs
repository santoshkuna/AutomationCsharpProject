using MB.Co.UIRegressionTestUtilities.Models;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace MB.Co.UIRegressionTestUtilities.Helpers
{
    public class PaginationHelper
    {
        public static PaginationDto GetTotalCountsAndPages<T>(string responseObj) =>
             JsonSerializer.Deserialize<PaginatedDto<IEnumerable<T>>>(responseObj).Pagination;

        public static T ReadFromApi<T>(string responseObj) =>
            JsonSerializer.Deserialize<T>(responseObj);
        public static T DeserializeResponse<T>(string responseObj) =>
            JsonSerializer.Deserialize<T>(responseObj);
        public static T GetPaginatedDtoItems<T>(string responseObj) =>
        JsonSerializer.Deserialize<T>(responseObj);

        public static string GenerateUrl(string url, Dictionary<string, string> param)
        {
            for (int i = 0; i < param.Count; i++)
            {
                var item = param.ElementAt(i);
                string pattern = $@"({item.Key}=).*?[&^]";
                string replacement = $"{item.Key}={item.Value}&";
                url = Regex.Replace(url, pattern, replacement);
            }
            return url;
        }


    }
}