using System;
using System.Collections.Generic;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// AI 综合健康报告响应（直接返回前端，不存库）
    /// </summary>
    public class HealthReportDto
    {
        /// <summary>
        /// 报告各项分析内容
        /// </summary>
        public List<HealthReportSectionDto> Sections { get; set; }

        /// <summary>
        /// 生成时间
        /// </summary>
        public string GeneratedAt { get; set; }
    }

    /// <summary>
    /// 报告单项
    /// </summary>
    public class HealthReportSectionDto
    {
        /// <summary>
        /// 分析维度标题，如"BMI 分析"、"血压状况"
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 详细分析内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 状态：normal | warning | danger | info
        /// </summary>
        public string Status { get; set; }
    }
}
