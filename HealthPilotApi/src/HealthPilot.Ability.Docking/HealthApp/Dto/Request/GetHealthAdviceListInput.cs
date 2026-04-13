using System;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Request
{
    /// <summary>
    /// 健康建议分页查询请求参数
    /// </summary>
    public class GetHealthAdviceListInput
    {
        /// <summary>
        /// 建议类型：diet | exercise | lifestyle | warning，可选
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 优先级：high | medium | low，可选
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// 页码，从 1 开始
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
