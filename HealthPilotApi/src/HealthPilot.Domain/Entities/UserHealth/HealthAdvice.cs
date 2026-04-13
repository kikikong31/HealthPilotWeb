using HealthPilot.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Entities.UserHealth
{
    /// <summary>
    /// 健康建议实体
    /// 存储系统或规则生成的健康提醒/建议
    /// </summary>
    public class HealthAdvice : AuditedEntity<string>
    {
        /// <summary>
        /// 带主键的构造函数
        /// </summary>
        public HealthAdvice(string id) : base(id) { }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public HealthAdvice() { }

        /// <summary>
        /// 用户Id，关联 User 表
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 建议类型：diet-饮食、exercise-运动、lifestyle-生活、warning-警示
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 建议标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 建议内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 优先级：high-高、medium-中、low-低
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// 导航属性：关联用户
        /// </summary>
        public User User { get; set; }
    }
}
