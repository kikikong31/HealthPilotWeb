using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Shared.Common.Paging
{
    public class PageResult<T>
    {
        public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

        public int Total { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public int TotalPages => (int)Math.Ceiling(Total * 1.0 / PageSize);

        public PageResult() { }

        public PageResult(
            IEnumerable<T> items,
            int total,
            int pageIndex,
            int pageSize)
        {
            Items = items.ToList();
            Total = total;
            PageIndex = pageIndex;
            PageSize = pageSize;
        }

        public static PageResult<T> Create(
            IEnumerable<T> items,
            int total,
            PageRequest request)
        {
            return new PageResult<T>(
                items,
                total,
                request.PageIndex,
                request.PageSize
            );
        }
    }
}
