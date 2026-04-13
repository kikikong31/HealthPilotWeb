using HealthPilot.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Entities.UserHealth
{
    /// <summary>
    /// 健康数据记录实体
    /// 用于存储用户每日的健康指标数据（血压、血糖、心率、运动、睡眠、体重等）
    /// </summary>
    public class HealthRecord : AuditedEntity<string>
    {
        /// <summary>
        /// 带主键的构造函数
        /// </summary>
        public HealthRecord(string id) : base(id) { }

        /// <summary>
        /// 无参构造函数，EF Core 需要
        /// </summary>
        public HealthRecord() { }

        /// <summary>
        /// 用户Id，关联 User 表
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 记录日期（不含时间），用于按天聚合和筛选
        /// </summary>
        public DateTime RecordDate { get; set; }

        /// <summary>
        /// 收缩压（mmHg）
        /// </summary>
        public int? BloodPressureSystolic { get; set; }

        /// <summary>
        /// 舒张压（mmHg）
        /// </summary>
        public int? BloodPressureDiastolic { get; set; }

        /// <summary>
        /// 血糖（mmol/L）
        /// </summary>
        public decimal? BloodSugar { get; set; }

        /// <summary>
        /// 心率（bpm）
        /// </summary>
        public int? HeartRate { get; set; }

        /// <summary>
        /// 运动时长（分钟）
        /// </summary>
        public int? ExerciseDuration { get; set; }

        /// <summary>
        /// 运动类型（如：跑步、游泳、骑行、瑜伽、健身、其他）
        /// </summary>
        public string? ExerciseType { get; set; }

        /// <summary>
        /// 消耗卡路里（可选，可由运动时长估算）
        /// </summary>
        public decimal? Calories { get; set; }

        /// <summary>
        /// 睡眠时长（小时）
        /// </summary>
        public decimal? SleepDuration { get; set; }

        /// <summary>
        /// 睡眠质量：excellent-优秀、good-良好、fair-一般、poor-较差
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

        /// <summary>
        /// 导航属性：关联用户
        /// </summary>
        public User User { get; set; }
    }
}
