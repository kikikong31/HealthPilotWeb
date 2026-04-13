using System.Collections.Generic;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 健康建议分页查询响应
    /// </summary>
    public class PagedHealthAdviceDto
    {
        public List<HealthAdviceDto> Items { get; set; }
        public int TotalCount { get; set; }
    }
}
