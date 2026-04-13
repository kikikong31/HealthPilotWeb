using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Shared.Common.Paging
{
    public class PageRequest
    {
        private const int MaxPageSize = 100;

        public int PageIndex { get; set; } = 1;

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        public int Skip => (PageIndex - 1) * PageSize;
    }
}
