using HealthPilot.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Entities.Evaluation
{
    /// <summary>
    /// SCL-90 测评记录实体
    /// 存储用户每次提交的测评结果（总分、均分、分析文案及 90 题作答、10 因子结果的 JSON）
    /// </summary>
    public class SCL90TestRecord : AuditedEntity<string>
    {
        public SCL90TestRecord(string id) : base(id) { }
        public SCL90TestRecord() { }

        /// <summary>用户 Id，关联 User 表</summary>
        public string UserId { get; set; }

        /// <summary>测评提交时间（与 CreationTime 可二选一，或保持一致）</summary>
        public DateTime TestTime { get; set; }

        /// <summary>总分（90 题得分之和，范围约 90～450）</summary>
        public int TotalPoint { get; set; }

        /// <summary>平均分（总分/90，保留两位小数）</summary>
        public decimal AverageScore { get; set; }

        /// <summary>总体分析文案（对应前端 psyResult.analysis）</summary>
        public string Analysis { get; set; }

        /// <summary>均分分析文案（对应前端 psyResult.avgAnalysis）</summary>
        public string AvgAnalysis { get; set; }

        /// <summary>10 个因子的得分与说明，JSON 序列化（前端 groupedQues）</summary>
        public string GroupedQuesJson { get; set; }

        /// <summary>90 题答题明细，JSON 序列化（前端 questionArr）</summary>
        public string QuestionArrJson { get; set; }

        /// <summary>预警因子数量（state>0 的因子个数），用于列表展示</summary>
        public int WarningFactorCount { get; set; }

        /// <summary>导航属性：关联用户</summary>
        public User User { get; set; }
    }
}
