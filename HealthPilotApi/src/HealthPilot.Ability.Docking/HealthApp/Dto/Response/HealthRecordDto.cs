using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 健康记录响应 DTO（列表项）
    /// 与前端 HealthData 结构保持一致
    /// </summary>
    public class HealthRecordDto
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string Date { get; set; }
        public BloodPressureDto? BloodPressure { get; set; }
        /// <summary>
        /// 血糖值（mmol/L）
        /// </summary>
        public decimal? BloodSugar { get; set; }
        /// <summary>
        /// 心率（bpm）
        /// </summary>
        public int? HeartRate { get; set; }
        public ExerciseDto? Exercise { get; set; }
        public SleepDto? Sleep { get; set; }
        /// <summary>
        /// 体重（kg）
        /// </summary>
        public decimal? Weight { get; set; }
        /// <summary>
        /// 身高（cm）
        /// </summary>
        public decimal? Height { get; set; }
        public string? Notes { get; set; }
        public string CreatedAt { get; set; }
    }

    public class BloodPressureDto
    {
        /// <summary>
        /// 收缩压（mmHg）
        /// </summary>
        public int Systolic { get; set; }
        /// <summary>
        /// 舒张压（mmHg）
        /// </summary>
        public int Diastolic { get; set; }
    }

    public class ExerciseDto
    {
       /// <summary>
       /// 时长（分钟）
       /// </summary>
        public int Duration { get; set; }
        /// <summary>
        /// 跑步，骑行，游泳，瑜伽，健身，其他
        /// </summary>
        public string Type { get; set; }

        public decimal? Calories { get; set; }
    }

    public class SleepDto
    {
        /// <summary>
        /// 睡眠时长（小时）
        /// </summary>
        public decimal Duration { get; set; }
        public string Quality { get; set; }  // excellent | good | fair | poor
    }

}
