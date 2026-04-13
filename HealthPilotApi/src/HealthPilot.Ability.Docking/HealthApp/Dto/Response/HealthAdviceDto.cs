using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// 健康建议 DTO
    /// </summary>
    public class HealthAdviceDto
    {
        /// <summary>
        /// 建议Id
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 用户Id
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 类型：diet | exercise | lifestyle | warning
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 优先级：high | medium | low
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// 创建时间（可返回友好文案如 "2小时前"，或 ISO 时间由前端格式化）
        /// </summary>
        public string CreatedAt { get; set; }
    }
}
