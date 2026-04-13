using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// SCL-90 总体结果（请求/响应共用）
    /// 与前端 psyResult 一致
    /// </summary>
    public class SCL90ResultDto
    {
        /// <summary>总分</summary>
        public int TotalPoint { get; set; }

        /// <summary>平均分，前端可为 string 如 "2.35"，后端序列化时统一成 number 即可</summary>
        public string AverageScore { get; set; }

        /// <summary>总体分析文案</summary>
        public string Analysis { get; set; }

        /// <summary>均分分析文案</summary>
        public string AvgAnalysis { get; set; }
    }
}
