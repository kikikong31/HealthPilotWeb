using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.EvaluationApp.Dto.Response
{
    /// <summary>
    /// 提交测评成功后的返回，供前端跳转详情页
    /// </summary>
    public class SCL90SubmitResultDto
    {
        /// <summary>本次测评记录 Id，前端跳转 /scl90/result/{Id}</summary>
        public string Id { get; set; }

        /// <summary>测评提交时间，ISO 格式</summary>
        public string CreatedAt { get; set; }

        /// <summary>总分（可选，便于前端展示）</summary>
        public int TotalPoint { get; set; }
    }
}
