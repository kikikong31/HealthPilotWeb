using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// SCL-90 因子结果（请求/响应共用）
    /// 与前端 SCL90Factor 字段一致
    /// </summary>
    public class SCL90FactorDto
    {
        /// <summary>因子名称，如 躯体化、强迫症状 等</summary>
        public string Name { get; set; }

        /// <summary>该因子包含的题目下标数组</summary>
        public int[] QuesIndexArr { get; set; }

        /// <summary>该因子下题目得分之和</summary>
        public int Total { get; set; }

        /// <summary>该因子均分（Total/题目数）</summary>
        public decimal AverageScore { get; set; }

        /// <summary>详细分析 HTML 或纯文本</summary>
        public string Analysis { get; set; }

        /// <summary>状态：0 正常，1 轻微预警，2 严重预警</summary>
        public int State { get; set; }

        /// <summary>简要结论，如「不存在抑郁症状」</summary>
        public string Intro { get; set; }

        /// <summary>该因子各档位说明（可选，详情页用）</summary>
        public List<SCL90FactorResultItemDto> Result { get; set; }
    }
}
