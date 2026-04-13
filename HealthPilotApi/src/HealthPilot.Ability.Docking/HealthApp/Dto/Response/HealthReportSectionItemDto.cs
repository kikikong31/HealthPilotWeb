namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// AI 中间解析：综合健康报告单项（内部用于反序列化）
    /// </summary>
    public class HealthReportSectionItemDto
    {
        public string title { get; set; }
        public string content { get; set; }

        /// <summary>
        /// 状态：normal | warning | danger | info
        /// </summary>
        public string status { get; set; }
    }
}
