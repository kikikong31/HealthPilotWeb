using HealthPilot.Ability.Docking.EvaluationApp.Dto.Request;
using HealthPilot.Ability.Docking.EvaluationApp.Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Ability.Services;

namespace HealthPilot.Ability.Docking.EvaluationApp
{
    public interface IEvaluationsService : IAbilityServicer
    {
        /// <summary>
        /// 提交测评
        /// 前端传入已计算好的 questionArr、groupedQues、psyResult，后端落库并返回 Id
        /// </summary>
        /// <param name="input">提交内容</param>
        /// <returns>本次测评 Id 及提交时间等</returns>
        Task<SCL90SubmitResultDto> SubmitAsync(SCL90SubmitInput input);

        /// <summary>
        /// 获取当前用户的测评历史列表（按时间倒序）
        /// </summary>
        /// <param name="page">页码，从 1 开始（可选，不传则返回全部或前 N 条）</param>
        /// <param name="pageSize">每页条数（可选）</param>
        /// <returns>列表项集合</returns>
        Task<List<SCL90TestListItemDto>> GetTestListAsync(int page = 1, int pageSize = 50);

        /// <summary>
        /// 获取单次测评详情（报告页用）
        /// </summary>
        /// <param name="id">测评记录 Id</param>
        /// <returns>完整测评数据，含 questionArr、groupedQues、psyResult</returns>
        Task<SCL90TestResultDto> GetTestResultAsync(string id);
    }
}
