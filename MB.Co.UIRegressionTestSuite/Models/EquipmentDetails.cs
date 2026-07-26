using MB.Co.UIRegressionTestUtilities.Models;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MB.Co.UIRegressionTestSuite.Models
{
    public class EquipmentDetail
    {
        [JsonPropertyName("marketId")]
        public int MarketId { get; set; }

        [JsonPropertyName("language")]
        public string Language { get; set; }

        [JsonPropertyName("vkt7")]
        public string Vkt7 { get; set; }

        [JsonPropertyName("baumuster")]
        public string Baumuster { get; set; }

        [JsonPropertyName("nst")]
        public string Nst { get; set; }

        [JsonPropertyName("categoryId")]
        public string CategoryId { get; set; }

        [JsonPropertyName("codeType")]
        public string CodeType { get; set; }

        [JsonPropertyName("legacyCodeType")]
        public object LegacyCodeType { get; set; }

        [JsonPropertyName("codeOwner")]
        public string CodeOwner { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("price")]
        public double Price { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("isPackage")]
        public bool IsPackage { get; set; }

        [JsonPropertyName("standardType")]
        public string StandardType { get; set; }

        [JsonPropertyName("packagedEquipment")]
        public object PackagedEquipment { get; set; }

        [JsonPropertyName("category")]
        public string Category { get; set; }

        [JsonPropertyName("group")]
        public string Group { get; set; }

        [JsonPropertyName("validFrom")]
        public DateTime ValidFrom { get; set; }

        [JsonPropertyName("validTo")]
        public object ValidTo { get; set; }
        public static EquipmentDetail MapUIRows(IReadOnlyList<IWebElement> cells, EquipmentDetail rowData)
        {
            rowData.Code = cells[1].Text;
            rowData.Description = cells[2].Text;
            rowData.Price = Convert.ToDouble(cells[4].Text.ToString().Trim().Split(" ")[0]);
            return rowData;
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
    }
}