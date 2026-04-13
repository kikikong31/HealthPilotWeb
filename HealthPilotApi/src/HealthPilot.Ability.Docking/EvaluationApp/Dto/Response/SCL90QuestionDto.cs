using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// SCL-90 单题作答（请求/响应共用）
    /// 与前端 SCL90Question 字段一致，便于 JSON 序列化
    /// </summary>
    public class SCL90QuestionDto
    {
        /// <summary>题目序号，0～89</summary>
        public int Index { get; set; }

        /// <summary>题干文本</summary>
        public string Question { get; set; }

        /// <summary>得分 1～5，未答可为 null</summary>
        public int? Point { get; set; }

        /// <summary>选项标识，如 A/B/C/D/E</summary>
        public string Options { get; set; }
    }
}
