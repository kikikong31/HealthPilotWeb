using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// 因子档位说明项（前端 factor.result 数组元素）
    /// </summary>
    public class SCL90FactorResultItemDto
    {
        public decimal Point { get; set; }
        public string Result { get; set; }
        public string Intro { get; set; }
    }
}
