using HealthPilot.Ability.Docking.HealthApp.Dto.Request;
using HealthPilot.Ability.Docking.HealthApp.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Ability.Services;

namespace HealthPilot.Ability.Docking.HealthApp
{
    /// <summary>
    /// 健康应用服务接口
    /// </summary>
    public interface IHealthAppService : IAbilityServicer
    {
        /// <summary>
        /// 获取仪表板聚合数据
        /// </summary>
        Task<DashboardDataDto> GetDashboardDataAsync();

        /// <summary>
        /// 分页获取健康记录列表
        /// </summary>
        Task<PagedHealthRecordDto> GetHealthRecordListAsync(GetHealthRecordListInput input);

        /// <summary>
        /// 新增健康记录
        /// </summary>
        Task<HealthRecordDto> AddHealthRecordAsync(CreateOrUpdateHealthRecordDto input);

        /// <summary>
        /// 更新健康记录
        /// </summary>
        Task<HealthRecordDto> UpdateHealthRecordAsync(string id, CreateOrUpdateHealthRecordDto input);

        /// <summary>
        /// 删除健康记录
        /// </summary>
        Task DeleteHealthRecordAsync(string id);

        /// <summary>
        /// 获取健康分析页聚合数据
        /// </summary>
        /// <param name="weightDays">体重趋势取最近几天，7 | 30 | 90，默认 90</param>
        /// <param name="chartDays">图表用完整记录取最近几天，默认 30</param>
        Task<HealthAnalysisDataDto> GetHealthAnalysisDataAsync(int weightDays = 90, int chartDays = 30);

        /// <summary>
        /// 分页获取健康建议列表（支持类型、优先级筛选）
        /// </summary>
        Task<PagedHealthAdviceDto> GetHealthAdviceListAsync(GetHealthAdviceListInput input);

        /// <summary>
        /// 删除健康建议
        /// </summary>
        Task DeleteHealthAdviceAsync(string id);

        /// <summary>
        /// AI 生成综合健康报告（直接返回，不存库）
        /// </summary>
        Task<HealthReportDto> GenerateHealthReportAsync();
    }
}
