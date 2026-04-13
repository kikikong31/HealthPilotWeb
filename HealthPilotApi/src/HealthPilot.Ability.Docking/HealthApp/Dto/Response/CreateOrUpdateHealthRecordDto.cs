using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 创建/更新健康记录请求 DTO
    /// 对应 HealthDataView 表单字段
    /// </summary>
    public class CreateOrUpdateHealthRecordDto
    {
        /// <summary>
        /// 记录日期，格式：yyyy-MM-dd
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 收缩压（mmHg）
        /// </summary>
        public int? Systolic { get; set; }

        /// <summary>
        /// 舒张压（mmHg）
        /// </summary>
        public int? Diastolic { get; set; }

        /// <summary>
        /// 血糖（mmol/L）
        /// </summary>
        public decimal? BloodSugar { get; set; }

        /// <summary>
        /// 心率（bpm）
        /// </summary>
        public int? HeartRate { get; set; }

        /// <summary>
        /// 运动类型
        /// </summary>
        public string? ExerciseType { get; set; }

        /// <summary>
        /// 运动时长（分钟）
        /// </summary>
        public int? ExerciseDuration { get; set; }

        /// <summary>
        /// 睡眠时长（小时）
        /// </summary>
        public decimal? SleepDuration { get; set; }

        /// <summary>
        /// 睡眠质量：excellent | good | fair | poor
        /// </summary>
        public string? SleepQuality { get; set; }

        /// <summary>
        /// 体重（kg）
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? Notes { get; set; }
    }
}
