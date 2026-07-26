using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MB.Co.UIRegressionTestUtilities.Helpers
{
    public class CompareHelper
    {
        public static bool CompareTwoObjects<T>(List<T> list1, List<T> list2)
        {
            bool areEqual = true;

            for (int i = 1; i < list1.Count; i++)
            {
                var properties = typeof(T).GetProperties();

                foreach (var property in properties)
                {
                    var value1 = property.GetValue(list1[i])?.ToString();
                    var value2 = property.GetValue(list2[i])?.ToString();
                    if (string.IsNullOrEmpty(value1) && string.IsNullOrEmpty(value2))
                    {
                        value1 = "0";
                        value2 = "0";
                    }
                    if (string.IsNullOrEmpty(value1) || string.IsNullOrEmpty(value2))
                    {
                        value1 = "0";
                        value2 = "0";
                    }
                    if (!string.Equals(value1, value2, StringComparison.Ordinal))
                    {
                        areEqual = false;
                        break;
                    }

                }

                if (!areEqual)
                {
                    break;
                }
            }

            return areEqual;
        }
    }
}