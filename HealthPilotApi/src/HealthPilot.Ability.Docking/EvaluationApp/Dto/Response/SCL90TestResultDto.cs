using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// SCL-90 单次测评完整结果
    /// 与前端 SCL90TestData 结构一致，供报告页直接绑定
    /// </summary>
    public class SCL90TestResultDto
    {
        /// <summary>测评记录 Id</summary>
        public string Id { get; set; }

        /// <summary>用户 Id</summary>
        public string UserId { get; set; }

        /// <summary>测评时间</summary>
        public string CreatedAt { get; set; }

        /// <summary>90 题作答明细</summary>
        public List<SCL90QuestionDto> QuestionArr { get; set; }

        /// <summary>10 个因子得分与说明</summary>
        public List<SCL90FactorDto> GroupedQues { get; set; }

        /// <summary>总体结果</summary>
        public SCL90ResultDto PsyResult { get; set; }
    }

}
