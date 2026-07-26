namespace MB.Co.UIRegressionTestSuite.Models.TestModels
{
    public class TestModels
    {
        public record PaginationRecord(string Id, string Controltable, string Resource, string Menu, string Link, string Tab, string? runtype = null, string? Typeclass = null, string? BM4 = null, string? TransactionId = null);
        public record TriggerDatefilters(string Id, string menu, string link, string triggerDate);
        public record VCRunDetails(string Id, string menu, string link, string tab, string typeclass);
        public record DCRunDetails(string menu, string link, string tab);
        public record StockStandard(string Id, string Menu, string Link, string Typeclass, string? option = null, string? selectedoption = null);

        public class TestData
        {
            public List<PaginationRecord>? Pagination { get; set; }
            public List<PaginationRecord>? RowsPerPage { get; set; }
            public List<PaginationRecord>? Settings { get; set; }
            public List<PaginationRecord>? orders { get; set; }
            public List<TriggerDatefilters>? Filters { get; set; }
            public List<VCRunDetails>? VCRunDetails { get; set; }
            public List<DCRunDetails>? DCRunDetails { get; set; }
            public List<StockStandard>? DownloadAndDelete { get; set; }
            public List<StockStandard>? VariantShare { get; set; }
            public List<PaginationRecord>? OrdersConsideredModals { get; set; }
            public List<PaginationRecord>? excelValidation { get; set; }
            public List<PaginationRecord>? Approvalflow { get; set; }
        }
    }
}