using System.Text.Json.Serialization;

namespace MB.Co.UIRegressionTestUtilities.Models
{
    /// <summary>
    /// Generic paginated class file
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PaginatedDto<T>
    {
        /// <summary>
        /// Generic class
        /// </summary>
        [property: JsonPropertyName("data")]
        public T Data { get; set; }

        /// <summary>
        /// Pagination class
        /// </summary>
        [property: JsonPropertyName("pagination")]
        public PaginationDto Pagination { get; set; }


    }
    public class PaginationDto
    {
        /// <summary>
        /// The Page Index.
        /// </summary>
        public int pageIndex { get; set; }

        /// <summary>
        /// The Page Size.
        /// </summary>
        public int pageSize { get; set; }

        /// <summary>
        /// The Total Pages
        /// </summary>
        public int totalPages { get; set; }

        /// <summary>
        /// The total items.
        /// </summary>
        public int totalItems { get; set; }

        /// <summary>
        /// The number of items matching the given filter.
        /// </summary>
        public int? filteredItems { get; set; }
    }
}