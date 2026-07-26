using MB.Co.UIRegressionTestUtilities.Models.Common;
using System.Text.Json.Serialization;
namespace MB.Co.UIRegressionTestSuite.Models
{
    public class DataIngestionResponse
    {
        [property: JsonPropertyName("status")]
        public bool Status { get; set; }
        [property: JsonPropertyName("comments")]
        public string Comments { get; set; } = string.Empty;
        [property: JsonPropertyName("serviceType")]
        public string ServiceType { get; set; } = string.Empty;
        [property: JsonPropertyName("frequency")]
        public string Frequency { get; set; } = string.Empty;
        [property: JsonPropertyName("marketid")]
        public int? Marketid { get; set; } = null;
        [property: JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty;
        [property: JsonPropertyName("ingestionTimeStamp")]
        public DateTime IngestionTimeStamp { get; set; }
        [property: JsonPropertyName("fileTimeStamp")]
        public DateTime FileTimeStamp { get; set; }
    }
    public class DataIngestionServiceMetaData
    {
        public ProductStream ProductStream { get; set; } = ProductStream.PC;
        public string[] Market { get; set; } = [];
        public DataIngestionService[] Services { get; set; } = [];
    }

    public class DataIngestionService
    {
        public string Name { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Endpoint { get; set; } = string.Empty;
        public DataIngestionSource[] Sources { get; set; } = [];
    }
    public class DataIngestionSource
    {
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string LastSuccessfulDate { get; set; } = "-";
        public string LastFailedDate { get; set; } = "-";
        public string NextPlannedDate { get; set; } = "-";
    }
}