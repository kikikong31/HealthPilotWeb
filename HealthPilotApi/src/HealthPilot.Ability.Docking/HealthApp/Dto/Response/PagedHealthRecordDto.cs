using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 健康记录分页查询响应
    /// </summary>
    public class PagedHealthRecordDto
    {
        public List<HealthRecordDto> Items { get; set; }
        public int TotalCount { get; set; }
    }
}
