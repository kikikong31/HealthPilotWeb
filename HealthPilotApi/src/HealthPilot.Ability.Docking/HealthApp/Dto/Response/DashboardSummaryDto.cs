using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 仪表板摘要 DTO
    /// 对应 Dashboard 顶部 4 个统计卡片
    /// </summary>
    public class DashboardSummaryDto
    {
        /// <summary>
        /// 最新 BMI（根据最新体重与 Profile 身高计算，无数据时为 null）
        /// </summary>
        public decimal? Bmi { get; set; }

        /// <summary>
        /// 最新心率（bpm）
        /// </summary>
        public int? HeartRate { get; set; }

        /// <summary>
        /// 最新血糖（mmol/L）
        /// </summary>
        public decimal? BloodSugar { get; set; }

        /// <summary>
        /// 最新睡眠时长（小时）
        /// </summary>
        public decimal? Sleep { get; set; }
    }
}
