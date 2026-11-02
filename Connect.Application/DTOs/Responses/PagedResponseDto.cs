using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public class PagedResponseDto<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalCount / PageSize)
                : 0;
    }
}
