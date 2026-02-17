using Data.Models;
using System.ComponentModel.DataAnnotations;

namespace Services.Dtos
{
    public class PaginationRequest
    {
        public int Page { get; set; } = 1;
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;

        public string? SortBy { get; set; }

        public string SortDirection { get; set; } = "asc";

        public QueryParams ToQueryParams() => new()
        {
            Page = Page,
            PageSize = PageSize,
            SortBy = SortBy,
            SortDirection = SortDirection
        };
    }
}
