using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 健康分析页聚合数据
    /// </summary>
    public class HealthAnalysisDataDto
    {
        /// <summary>
        /// 摘要（最新一条记录的各项指标 + BMI，用于分析页状态标签）
        /// </summary>
        public HealthAnalysisSummaryDto Summary { get; set; }

        /// <summary>
        /// 体重趋势（按日期升序，无记录日期 Weight = 0）
        /// </summary>
        public List<WeightTrendItemDto> WeightTrend { get; set; }

        /// <summary>
        /// 近期完整健康记录（按日期倒序），用于各图表渲染
        /// </summary>
        public List<HealthRecordDto> Records { get; set; }
    }

    /// <summary>
    /// 健康分析摘要（比仪表板多血压字段）
    /// </summary>
    public class HealthAnalysisSummaryDto
    {
        /// <summary>
        /// 当前 BMI（体重/身高²，无数据时为 null）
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

        /// <summary>
        /// 最新收缩压（mmHg）
        /// </summary>
        public int? BloodPressureSystolic { get; set; }

        /// <summary>
        /// 最新舒张压（mmHg）
        /// </summary>
        public int? BloodPressureDiastolic { get; set; }
    }
}
