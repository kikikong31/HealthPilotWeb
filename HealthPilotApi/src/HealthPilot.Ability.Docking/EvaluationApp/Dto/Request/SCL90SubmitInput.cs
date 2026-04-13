using HealthPilot.Ability.Docking.EvaluationApp.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Request
{
    /// <summary>
    /// 提交 SCL-90 测评请求体
    /// 前端在测评页计算好 questionArr、groupedQues、psyResult 后一次性提交
    /// </summary>
    public class SCL90SubmitInput
    {
        /// <summary>90 题作答列表（index、question、point、options）</summary>
        public List<SCL90QuestionDto> QuestionArr { get; set; }

        /// <summary>10 个因子得分与说明（name、total、averageScore、state、intro、analysis 等）</summary>
        public List<SCL90FactorDto> GroupedQues { get; set; }

        /// <summary>总体结果（totalPoint、averageScore、analysis、avgAnalysis）</summary>
        public SCL90ResultDto PsyResult { get; set; }
    }
}
