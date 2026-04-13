using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 体重趋势项 DTO
    /// </summary>
    public class WeightTrendItemDto
    {
        /// <summary>
        /// 日期显示文本（如：2月18日）或 ISO 日期
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 体重（kg）
        /// </summary>
        public decimal Weight { get; set; }
    }
}
