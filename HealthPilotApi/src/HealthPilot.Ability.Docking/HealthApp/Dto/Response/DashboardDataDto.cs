using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 仪表板聚合接口响应 DTO
    /// 包含摘要数据、体重趋势、健康建议
    /// </summary>
    public class DashboardDataDto
    {
        /// <summary>
        /// 仪表板摘要数据
        /// </summary>
        public DashboardSummaryDto Summary { get; set; }

        /// <summary>
        /// 最近 N 天体重趋势（用于折线图）
        /// </summary>
        public List<WeightTrendItemDto> WeightTrend { get; set; }

        /// <summary>
        /// 最近健康建议列表
        /// </summary>
        public List<HealthAdviceDto> RecentAdvice { get; set; }
    }
}
