using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Data.Models
{
    public class QueryParams
    {
        [Range(1, 100, ErrorMessage = "PageSize должен быть от 1 до 100")]
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; }
        public string SortDirection { get; set; } = "asc";
        public int Skip => (Page - 1) * PageSize;
        public int Take => PageSize;
    }
}
