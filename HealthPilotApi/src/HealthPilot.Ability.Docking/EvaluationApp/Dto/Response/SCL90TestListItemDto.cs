using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// 测评历史列表项
    /// 与前端 SCL90ListView 使用的字段一致
    /// </summary>
    public class SCL90TestListItemDto
    {
        /// <summary>测评记录 Id</summary>
        public string Id { get; set; }

        /// <summary>测评时间，建议 ISO 或 yyyy-MM-ddTHH:mm:ss</summary>
        public string CreatedAt { get; set; }

        /// <summary>总分</summary>
        public int TotalPoint { get; set; }

        /// <summary>平均分（单项均分）</summary>
        public decimal AverageScore { get; set; }

        /// <summary>预警因子数量（state>0 的个数）</summary>
        public int WarningFactorCount { get; set; }
    }
}
