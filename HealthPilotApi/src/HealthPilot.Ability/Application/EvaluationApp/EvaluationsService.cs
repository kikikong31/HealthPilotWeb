using HealthPilot.Ability.Docking.EvaluationApp;
using HealthPilot.Ability.Docking.EvaluationApp.Dto.Request;
using HealthPilot.Ability.Docking.EvaluationApp.Dto.Response;
using HealthPilot.Domain.Entities.Evaluation;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Youshow.Ace.Ability;
using Youshow.Ace.AspNetCore.Jwt;
using Youshow.Ace.Domain.Repository;

namespace HealthPilot.Ability.Application.EvaluationApp
{
    /// <summary>
    /// SCL-90 心理测评应用服务实现
    /// 负责测评提交、列表、详情的读写；题目与因子计算逻辑保留在前端
    /// </summary>
    public class EvaluationsService : AbilityServicer, IEvaluationsService
    {
        public IRepository<SCL90TestRecord> RecordRepo { get; set; }
        public ICurrentClaims CurrentClaims { get; set; }

        /// <summary>
        /// 提交测评
        /// POST /app/SCL90/Submit
        /// </summary>
        /// <param name="input">90 题作答、10 因子结果、总体结果（前端已计算）</param>
        /// <returns>测评记录 Id、提交时间、总分</returns>
        public async Task<SCL90SubmitResultDto> SubmitAsync(SCL90SubmitInput input)
        {
            if (input?.QuestionArr == null || input.GroupedQues == null || input.PsyResult == null)
                throw new ArgumentException("Submission content is incomplete: QuestionArr, GroupedQues, PsyResult cannot be empty");

            var userId = CurrentClaims["UserId"];
            var id = Guid.NewGuid().ToString("N");
            var now = DateTime.Now;

            // 统计预警因子数（state > 0）
            var warningCount = input.GroupedQues?.Count(f => f.State > 0) ?? 0;

            var entity = new SCL90TestRecord(id)
            {
                UserId = userId,
                TestTime = now,
                CreationTime = now,
                TotalPoint = input.PsyResult.TotalPoint,
                AverageScore = decimal.TryParse(input.PsyResult.AverageScore, out var avg) ? avg : 0,
                Analysis = input.PsyResult.Analysis ?? "",
                AvgAnalysis = input.PsyResult.AvgAnalysis ?? "",
                GroupedQuesJson = JsonSerializer.Serialize(input.GroupedQues),
                QuestionArrJson = JsonSerializer.Serialize(input.QuestionArr),
                WarningFactorCount = warningCount,
            };

            await RecordRepo.InsertAsync(entity);

            return new SCL90SubmitResultDto
            {
                Id = entity.Id,
                CreatedAt = entity.CreationTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                TotalPoint = entity.TotalPoint,
            };
        }

        /// <summary>
        /// 测评历史列表
        /// GET /app/SCL90/GetTestList?page=1&pageSize=50
        /// </summary>
        public async Task<List<SCL90TestListItemDto>> GetTestListAsync(int page = 1, int pageSize = 50)
        {
            var userId = CurrentClaims["UserId"];

            var list = await RecordRepo
                .Where(r => r.UserId == userId && !r.IsDeleted)
                .OrderByDescending(r => r.CreationTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new SCL90TestListItemDto
                {
                    Id = r.Id,
                    CreatedAt = r.CreationTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                    TotalPoint = r.TotalPoint,
                    AverageScore = r.AverageScore,
                    WarningFactorCount = r.WarningFactorCount,
                })
                .ToListAsync();

            return list;
        }

        /// <summary>
        /// 测评详情（报告页）
        /// GET /app/SCL90/GetTestResult?id=xxx
        /// </summary>
        /// <param name="id">测评记录 Id</param>
        public async Task<SCL90TestResultDto> GetTestResultAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Test record ID cannot be empty");

            var userId = CurrentClaims["UserId"];
            var record = await RecordRepo.FirstOrDefaultAsync(r =>
                r.Id == id && r.UserId == userId && !r.IsDeleted);

            if (record == null)
                throw new KeyNotFoundException("Test record not found or no permission to view");

            var questionArr = string.IsNullOrEmpty(record.QuestionArrJson)
                ? new List<SCL90QuestionDto>()
                : JsonSerializer.Deserialize<List<SCL90QuestionDto>>(record.QuestionArrJson);

            var groupedQues = string.IsNullOrEmpty(record.GroupedQuesJson)
                ? new List<SCL90FactorDto>()
                : JsonSerializer.Deserialize<List<SCL90FactorDto>>(record.GroupedQuesJson);

            return new SCL90TestResultDto
            {
                Id = record.Id,
                UserId = record.UserId,
                CreatedAt = record.CreationTime.ToString("yyyy-MM-ddTHH:mm:ss"),
                QuestionArr = questionArr ?? new List<SCL90QuestionDto>(),
                GroupedQues = groupedQues ?? new List<SCL90FactorDto>(),
                PsyResult = new SCL90ResultDto
                {
                    TotalPoint = record.TotalPoint,
                    AverageScore = record.AverageScore.ToString("F2"),
                    Analysis = record.Analysis,
                    AvgAnalysis = record.AvgAnalysis,
                },
            };
        }
    }
}
