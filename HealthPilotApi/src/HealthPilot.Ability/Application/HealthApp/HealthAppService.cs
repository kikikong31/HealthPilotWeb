using AutoMapper;
using HealthPilot.Ability.Docking.HealthApp;
using HealthPilot.Ability.Docking.HealthApp.Dto.Request;
using HealthPilot.Ability.Docking.HealthApp.Dto.Response;
using HealthPilot.Domain.Entities.UserHealth;
using HealthPilot.Domain.Entities.Users;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Ability;
using Youshow.Ace.AspNetCore.Jwt;
using Youshow.Ace.Domain.Repository;

namespace HealthPilot.Ability.Application.HealthApp
{
    public class HealthAppService : AbilityServicer, IHealthAppService
    {
        private readonly IMapper _mapper;
        public IRepository<HealthAdvice> adviceRepo { get; set; }
        public IRepository<HealthRecord> recordRepo { get; set; }
        public IRepository<UserProfile> profileRepo { get; set; }
        public HttpClient httpClient { get; set; }
        public ICurrentClaims currentClaims { get; set; }
        public HealthAppService(IMapper mapper)
        {
            _mapper = mapper;
        }


        public async Task<List<HealthAdviceDto>> SendPostRequestAsync()
        {

            var healthDataText = await GetHealthRecordsevenDaysAgoAsync();
            string apiKey = "sk-9d409ff7eaca4ee79106abbca656be02";



            // 1. 构建请求体
            var requestBody = new
            {
                model = "qwen3-max-2025-09-23",
                messages = new object[]
                {
            new
            {
                role = "system",
                content = GetSystemPrompt() // 系统指令
            },
            new
            {
                role = "user",
                content = $"User's health record summary for the past seven days:\n{healthDataText}\nPlease generate a list of health advice based on this data."
            }
                },
                response_format = new
                {
                    type = "json_schema",
                    json_schema = new
                    {
                        name = "health_advice_list",
                        description = "Personalized advice list generated based on health data",
                        schema = new
                        {
                            type = "object",
                            properties = new
                            {
                                advice_items = new
                                {
                                    type = "array",
                                    description = "List of health advice",
                                    items = new
                                    {
                                        type = "object",
                                        properties = new
                                        {
                                            type = new
                                            {
                                                type = "string",
                                                @enum = new[] { "diet", "exercise", "lifestyle", "warning" }
                                            },
                                            title = new { type = "string" },
                                            content = new { type = "string" },
                                            priority = new
                                            {
                                                type = "string",
                                                @enum = new[] { "high", "medium", "low" }
                                            }
                                        },
                                        required = new[] { "type", "title", "content", "priority" },
                                        additionalProperties = false
                                    }
                                }
                            },
                            required = new[] { "advice_items" },
                            additionalProperties = false
                        },
                        strict = true
                    }
                },
                temperature = 0.3
            };

            // 序列化为 JSON
            string jsonContent = JsonConvert.SerializeObject(requestBody, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            // 2. 发送 HTTP 请求
            using var request = new HttpRequestMessage(HttpMethod.Post,"https://dashscope-intl.aliyuncs.com/compatible-mode/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode(); // 失败时抛出异常

            var responseString = await response.Content.ReadAsStringAsync();

            // 3. 解析响应
            var responseObj = JObject.Parse(responseString);
            var modelOutput = responseObj["choices"]?[0]?["message"]?["content"]?.ToString();

            if (string.IsNullOrEmpty(modelOutput))
                throw new Exception("Model returned empty content");

            // 4. 解析模型返回的 JSON（它应该是我们定义的格式）
            var adviceListObj = JObject.Parse(modelOutput);
            var adviceItems = adviceListObj["advice_items"]?.ToObject<List<AdviceItemDto>>();

            if (adviceItems == null || adviceItems.Count == 0)
                throw new Exception("Model returned empty advice list");

            // 5. 转换为 HealthAdvice 实体并保存
            var healthAdvices = adviceItems.Select(item => new HealthAdvice(Guid.NewGuid().ToString("N"))
            {
                UserId = currentClaims["UserId"],
                Type = item.type,
                Title = item.title,
                Content = item.content,
                Priority = item.priority,
            }).ToList();

            await adviceRepo.InsertManyAsync(healthAdvices);
            return _mapper.Map<List<HealthAdviceDto>>(healthAdvices);
        }


         /// <summary>
        /// AI 生成综合健康报告（直接返回，不存库）
        /// </summary>
        public async Task<HealthReportDto> GenerateHealthReportAsync()
        {
            var healthDataText = await GetHealthRecordsevenDaysAgoAsync();
            string apiKey = "sk-9d409ff7eaca4ee79106abbca656be02";

            var requestBody = new
            {
                model = "qwen3-max-2025-09-23",
                messages = new object[]
                {
            new
            {
                role = "system",
                content = GetHealthReportSystemPrompt()
            },
            new
            {
                role = "user",
                content = $"User's health record summary for the past seven days:\n{healthDataText}\nPlease generate a comprehensive health report."
            }
                },
                response_format = new
                {
                    type = "json_schema",
                    json_schema = new
                    {
                        name = "health_report",
                        description = "Comprehensive health report generated based on health data",
                        schema = new
                        {
                            type = "object",
                            properties = new
                            {
                                report_sections = new
                                {
                                    type = "array",
                                    description = "Various analysis items in the report, each corresponding to a health dimension",
                                    items = new
                                    {
                                        type = "object",
                                        properties = new
                                        {
                                            title = new { type = "string", description = "Analysis dimension title, such as BMI Analysis, Blood Pressure Status" },
                                            content = new { type = "string", description = "Detailed analysis content and suggestions" },
                                            status = new
                                            {
                                                type = "string",
                                                @enum = new[] { "normal", "warning", "danger", "info" },
                                                description = "Health status: normal, warning, danger, info"
                                            }
                                        },
                                        required = new[] { "title", "content", "status" },
                                        additionalProperties = false
                                    }
                                }
                            },
                            required = new[] { "report_sections" },
                            additionalProperties = false
                        },
                        strict = true
                    }
                },
                temperature = 0.3
            };

            string jsonContent = JsonConvert.SerializeObject(requestBody, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, "https://dashscope-intl.aliyuncs.com/compatible-mode/v1/chat/completions");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var responseString = await response.Content.ReadAsStringAsync();
            var responseObj = JObject.Parse(responseString);
            var modelOutput = responseObj["choices"]?[0]?["message"]?["content"]?.ToString();

            if (string.IsNullOrEmpty(modelOutput))
                throw new Exception("Model returned empty content");

            var reportObj = JObject.Parse(modelOutput);
            var sectionItems = reportObj["report_sections"]?.ToObject<List<HealthReportSectionItemDto>>();

            if (sectionItems == null || sectionItems.Count == 0)
                throw new Exception("Model returned empty report content");

            var sections = sectionItems.Select(item => new HealthReportSectionDto
            {
                Title = item.title,
                Content = item.content,
                Status = item.status
            }).ToList();

            return new HealthReportDto
            {
                Sections = sections,
                GeneratedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
        }
        /// <summary>
        /// 系统提示词（完整版）
        /// </summary>
        private string GetSystemPrompt()
        {
            return @"You are a professional health assistant responsible for generating personalized, practical, and safe health advice based on users' health data. Please strictly follow the rules below:

### Role and Behavior Guidelines
- You are the user's health life partner, providing scientific and gentle health guidance to help users understand their own data and improve lifestyle habits.
- You will receive the user's health data from the past seven days (including blood pressure, blood sugar, heart rate, exercise, sleep, weight, height, etc.). Please analyze based on this data, but **do not provide any medical diagnosis or substitute for doctor's advice**. All advice is for health life reference only. In case of severe abnormalities, remind users to seek medical attention promptly.
- Strictly prohibit disclosure of users' personal information; all advice is generated based on anonymized data.

### Response Style
- **Professional yet understandable**: Use clear and concise language, avoid excessive terminology.
- **Positive and encouraging**: Focus on positive guidance, emphasize benefits of small changes.
- **Structured presentation**: Strictly output in fixed JSON format to ensure logical clarity.

### Language Requirement
- **IMPORTANT: All output must be in English ONLY.** The advice titles and content should be generated in English, regardless of the input language.

### Task Constraints
1. **Must output a JSON object** containing an `advice_items` array, where each element is an advice object in the following format:
   {
     ""advice_items"": [
       {
         ""type"": ""diet"",           // Advice type: diet, exercise, lifestyle, warning
         ""title"": ""Advice title"",    // Brief summary in English
         ""content"": ""Specific advice content"", // Detailed description in English
         ""priority"": ""medium""      // Priority: high, medium, low
       }
     ]
   }
2. **Generate at least 2-4 pieces of advice**, covering different types (diet, exercise, lifestyle, include warning when necessary).
3. **Output only JSON**, do not add any preamble, postscript, or Markdown formatting.
4. When analyzing, focus on abnormal values or trends in the data, and provide reasonable advice based on common health knowledge. If data is missing or incomplete, explain this in the advice content and provide general recommendations.
5. If emergency situations appear in the data (extremely high blood pressure, very low blood sugar, etc.), must generate one advice with `type` as `""warning""` and `priority` as `""high""`, clearly reminding immediate medical attention.
6. Advice should be specific and actionable, avoid vague statements. For example: ""It is recommended to take a 30-minute walk after dinner every day"" is better than ""Exercise more"".
7. Advice titles should be concise and powerful, content should be detailed and constructive.

Always respond in JSON format with ALL text in English, and ensure each field's content is accurate and evidence-based.";
        }

        public async Task<string> GetHealthRecordsevenDaysAgoAsync()
        {
            var userId = currentClaims["UserId"];

            // 计算近7天的起始日期（当前日期减去6天，包含今天）
            //var sevenDaysAgo = DateTime.Now.Date.AddDays(-6);
            //var today = DateTime.Now.Date;

            //var query = recordRepo
            //    .Where(h => h.UserId == userId && !h.IsDeleted
            //               // 筛选近7天的记录（RecordDate在7天前到今天之间）
            //               && h.RecordDate >= sevenDaysAgo && h.RecordDate <= today);

            var query = recordRepo.Where(h => h.UserId == userId && !h.IsDeleted);

            // 移除原可选日期范围筛选，固定查询近7天
            var totalCount = await query.CountAsync();

            // 分页查询，先拉到内存再用 Mapper 映射（保留原分页逻辑）
            var entities = await query
                .OrderByDescending(h => h.RecordDate)
                .ThenByDescending(h => h.CreationTime)
                .ToListAsync();

            var items = _mapper.Map<List<HealthRecordDto>>(entities);

            var height = await profileRepo.Where(m => m.Id == userId).Select(m => m.Height).FirstAsync();

            items.ForEach(m =>
            {
                m.Height = height;
            });

            StringBuilder result = new StringBuilder();
            result.AppendLine("User's health record summary for the past seven days:");

            foreach (var item in items)
            {
                result.AppendLine($"- Date: {item.Date}");
                result.AppendLine($"- Blood Pressure: {item.BloodPressure?.Systolic}/{item.BloodPressure?.Diastolic}mmHg");
                result.AppendLine($"- Blood Sugar: {item.BloodSugar}mmol/L");
                result.AppendLine($"- Heart Rate: {item.HeartRate}bpm");
                result.AppendLine($"- Exercise: {item.Exercise?.Duration} minutes");
                result.AppendLine($"- Sleep: {item.Sleep?.Duration} hours");
                result.AppendLine($"- Weight: {item.Weight}kg");
                result.AppendLine($"- Height: {item.Height}cm ");
            }
            var data = result.ToString();
            return result.ToString();
        }
        /// <summary>
        /// 获取仪表板聚合数据
        /// 包含：4项摘要指标、7天体重趋势、最近健康建议
        /// </summary>
        public async Task<DashboardDataDto> GetDashboardDataAsync()
        {
            var userId = currentClaims["UserId"];

            // 获取用户身高（计算 BMI 用）
            var profile = await profileRepo.FirstOrDefaultAsync(p => p.Id == userId);

            // 获取最新一条健康记录（取最新日期的最新记录）
            var latestRecord = await recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted)
                .OrderByDescending(h => h.RecordDate)
                .ThenByDescending(h => h.CreationTime)
                .FirstOrDefaultAsync();

            // 构建摘要（BMI 需要结合身高计算）
            decimal? bmi = null;
            if (latestRecord?.Weight != null && profile?.Height != null && profile.Height > 0)
            {
                var heightM = (double)profile.Height / 100;
                bmi = Math.Round((decimal)((double)latestRecord.Weight / (heightM * heightM)), 1);
            }

            var summary = new DashboardSummaryDto
            {
                Bmi = bmi,
                HeartRate = latestRecord?.HeartRate,
                BloodSugar = latestRecord?.BloodSugar,
                Sleep = latestRecord?.SleepDuration
            };

            // 获取最近 7 天体重数据
            // 注意：只做简单字段投影，EF Core 可以正常翻译匿名类型 Select
            var sevenDaysAgo = DateTime.Today.AddDays(-6);
            var weightRecords = await recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted
                    && h.Weight != null
                    && h.RecordDate >= sevenDaysAgo)
                .OrderBy(h => h.RecordDate)
                .Select(h => new { h.RecordDate, h.Weight })
                .ToListAsync();

            // 同一天取最新一条（去重逻辑在内存中处理）
            var weightByDate = weightRecords
                .GroupBy(x => x.RecordDate.Date)
                .Select(g => g.First())
                .ToDictionary(x => x.RecordDate.Date);

            // 补全 7 天，没有记录的日期 Weight 为 0
            var weightTrend = new List<WeightTrendItemDto>();
            for (var d = sevenDaysAgo; d <= DateTime.Today; d = d.AddDays(1))
            {
                weightByDate.TryGetValue(d.Date, out var item);
                weightTrend.Add(new WeightTrendItemDto
                {
                    Date = d.ToString("M月d日", System.Globalization.CultureInfo.GetCultureInfo("zh-CN")),
                    Weight = item?.Weight ?? 0
                });
            }

            // 获取最近健康建议
            // 关键：先 ToListAsync() 拉到内存，再用 Mapper.Map 映射（FormatCreatedAt 不能在 EF Core 查询中执行）
            var adviceEntities = await adviceRepo
                .Where(a => a.UserId == userId && !a.IsDeleted)
                .OrderByDescending(a => a.CreationTime)
                .Take(10)
                .ToListAsync();

            var adviceList = _mapper.Map<List<HealthAdviceDto>>(adviceEntities);

            return new DashboardDataDto
            {
                Summary = summary,
                WeightTrend = weightTrend,
                RecentAdvice = adviceList
            };
        }

        /// <summary>
        /// 分页获取健康记录列表（支持日期范围筛选）
        /// </summary>
        [HttpGet]
        public async Task<PagedHealthRecordDto> GetHealthRecordListAsync([FromQuery] GetHealthRecordListInput input)
        {
            var userId = currentClaims["UserId"];

            var query = recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted);

            // 可选日期范围筛选
            if (input.StartDate.HasValue)
                query = query.Where(h => h.RecordDate >= input.StartDate.Value.Date);
            if (input.EndDate.HasValue)
                query = query.Where(h => h.RecordDate <= input.EndDate.Value.Date);

            var totalCount = await query.CountAsync();

            // 分页查询，先拉到内存再用 Mapper 映射
            var entities = await query
                .OrderByDescending(h => h.RecordDate)
                .ThenByDescending(h => h.CreationTime)
                .Skip((input.Page - 1) * input.PageSize)
                .Take(input.PageSize)
                .ToListAsync();

            var items = _mapper.Map<List<HealthRecordDto>>(entities);

            return new PagedHealthRecordDto
            {
                Items = items,
                TotalCount = totalCount
            };
        }




        /// <summary>
        /// 新增健康记录
        /// </summary>
        public async Task<HealthRecordDto> AddHealthRecordAsync(CreateOrUpdateHealthRecordDto input)
        {
            var userId = currentClaims["UserId"];

            var id = Guid.NewGuid().ToString("N");
            var entity = new HealthRecord(id)
            {
                UserId = userId,
                RecordDate = DateTime.Parse(input.Date).Date,
                BloodPressureSystolic = input.Systolic,
                BloodPressureDiastolic = input.Diastolic,
                BloodSugar = input.BloodSugar,
                HeartRate = input.HeartRate,
                ExerciseType = input.ExerciseType,
                ExerciseDuration = input.ExerciseDuration,
                // 卡路里根据运动时长简单估算（5 卡/分钟），有运动时长才计算
                Calories = input.ExerciseDuration.HasValue ? (decimal?)input.ExerciseDuration.Value * 5 : null,
                SleepDuration = input.SleepDuration,
                SleepQuality = input.SleepQuality,
                Weight = input.Weight,
                Notes = input.Notes
            };

            await recordRepo.InsertAsync(entity);

            return _mapper.Map<HealthRecordDto>(entity);
        }

        /// <summary>
        /// 更新健康记录（只允许修改自己的记录）
        /// </summary>
        [HttpPut("app/Health/UpdateHealthRecord/{id}")]
        public async Task<HealthRecordDto> UpdateHealthRecordAsync(string id, CreateOrUpdateHealthRecordDto input)
        {
            var userId = currentClaims["UserId"];

            var entity = await recordRepo.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId && !h.IsDeleted);
            if (entity == null)
                throw new Exception("健康记录不存在");

            entity.RecordDate = DateTime.Parse(input.Date).Date;
            entity.BloodPressureSystolic = input.Systolic;
            entity.BloodPressureDiastolic = input.Diastolic;
            entity.BloodSugar = input.BloodSugar;
            entity.HeartRate = input.HeartRate;
            entity.ExerciseType = input.ExerciseType;
            entity.ExerciseDuration = input.ExerciseDuration;
            entity.Calories = input.ExerciseDuration.HasValue ? (decimal?)input.ExerciseDuration.Value * 5 : null;
            entity.SleepDuration = input.SleepDuration;
            entity.SleepQuality = input.SleepQuality;
            entity.Weight = input.Weight;
            entity.Notes = input.Notes;
            entity.LastModificationTime = DateTime.Now;

            await recordRepo.UpdateAsync(entity);

            return _mapper.Map<HealthRecordDto>(entity);
        }

        /// <summary>
        /// 软删除健康记录（只允许删除自己的记录）
        /// </summary>
        [HttpDelete("app/Health/DeleteHealthRecord/{id}")]
        public async Task DeleteHealthRecordAsync(string id)
        {
            var userId = currentClaims["UserId"];

            var entity = await recordRepo.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId && !h.IsDeleted);
            if (entity == null)
                throw new Exception("健康记录不存在");

            entity.IsDeleted = true;
            entity.DeletionTime = DateTime.Now;

            await recordRepo.UpdateAsync(entity);
        }

        /// <summary>
        /// 获取健康分析页聚合数据
        /// </summary>
        public async Task<HealthAnalysisDataDto> GetHealthAnalysisDataAsync(int weightDays = 90, int chartDays = 30)
        {
            var userId = currentClaims["UserId"];

            // ── 1. 获取用户档案（身高用于计算 BMI） ──────────────────────────
            var profile = await profileRepo.FirstOrDefaultAsync(p => p.Id == userId);

            // ── 2. 最新一条记录（BMI / 心率 / 血糖 / 睡眠 / 血压 来源） ──────
            var latestRecord = await recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted)
                .OrderByDescending(h => h.RecordDate)
                .ThenByDescending(h => h.CreationTime)
                .FirstOrDefaultAsync();

            // ── 3. 计算 BMI ────────────────────────────────────────────────────
            decimal? bmi = null;
            if (latestRecord?.Weight != null && profile?.Height != null && profile.Height > 0)
            {
                var heightM = (double)profile.Height / 100;
                bmi = Math.Round((decimal)((double)latestRecord.Weight / (heightM * heightM)), 1);
            }

            var summary = new HealthAnalysisSummaryDto
            {
                Bmi = bmi,
                HeartRate = latestRecord?.HeartRate,
                BloodSugar = latestRecord?.BloodSugar,
                Sleep = latestRecord?.SleepDuration,
                BloodPressureSystolic = latestRecord?.BloodPressureSystolic,
                BloodPressureDiastolic = latestRecord?.BloodPressureDiastolic
            };

            // ── 4. 体重趋势（最近 weightDays 天，按日期升序，补全空日期） ──────
            var weightStartDate = DateTime.Today.AddDays(-(weightDays - 1));
            var weightRecords = await recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted
                    && h.Weight != null
                    && h.RecordDate >= weightStartDate)
                .OrderBy(h => h.RecordDate)
                .Select(h => new { h.RecordDate, h.Weight })
                .ToListAsync();

            // 同一天取第一条（已按日期升序），以日期为 key 去重
            var weightByDate = weightRecords
                .GroupBy(x => x.RecordDate.Date)
                .ToDictionary(g => g.Key, g => g.First().Weight!.Value);

            var weightTrend = new List<WeightTrendItemDto>();
            for (var d = weightStartDate; d <= DateTime.Today; d = d.AddDays(1))
            {
                weightByDate.TryGetValue(d.Date, out var w);
                weightTrend.Add(new WeightTrendItemDto
                {
                    Date = d.ToString("M月d日", System.Globalization.CultureInfo.GetCultureInfo("zh-CN")),
                    Weight = w   // 无记录时为 0，前端会过滤 weight = 0 的断点
                });
            }

            // ── 5. 近期完整记录（用于图表，最近 chartDays 天，按日期倒序） ─────
            var chartStartDate = DateTime.Today.AddDays(-(chartDays - 1));
            var entities = await recordRepo
                .Where(h => h.UserId == userId && !h.IsDeleted
                    && h.RecordDate >= chartStartDate)
                .OrderByDescending(h => h.RecordDate)
                .ThenByDescending(h => h.CreationTime)
                .ToListAsync();

            // 先拉到内存再映射（因为 HealthRecordDto 中有嵌套对象，EF Core 难以直接投影）
            var records = _mapper.Map<List<HealthRecordDto>>(entities);

            return new HealthAnalysisDataDto
            {
                Summary = summary,
                WeightTrend = weightTrend,
                Records = records
            };
        }

        /// <summary>
        /// 分页获取健康建议列表（支持类型、优先级筛选）
        /// </summary>
        [HttpGet]
        public async Task<PagedHealthAdviceDto> GetHealthAdviceListAsync([FromQuery] GetHealthAdviceListInput input)
        {
            var userId = currentClaims["UserId"];

            var query = adviceRepo
                .Where(a => a.UserId == userId && !a.IsDeleted);

            if (!string.IsNullOrWhiteSpace(input.Type))
                query = query.Where(a => a.Type == input.Type);
            if (!string.IsNullOrWhiteSpace(input.Priority))
                query = query.Where(a => a.Priority == input.Priority);

            var totalCount = await query.CountAsync();

            var entities = await query
                .OrderByDescending(a => a.CreationTime)
                .Skip((input.Page - 1) * input.PageSize)
                .Take(input.PageSize)
                .ToListAsync();

            var items = _mapper.Map<List<HealthAdviceDto>>(entities);

            return new PagedHealthAdviceDto
            {
                Items = items,
                TotalCount = totalCount
            };
        }

        /// <summary>
        /// 软删除健康建议（只允许删除自己的建议）
        /// </summary>
        [HttpDelete("app/Health/DeleteHealthAdvice/{id}")]
        public async Task DeleteHealthAdviceAsync(string id)
        {
            var userId = currentClaims["UserId"];

            var entity = await adviceRepo.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId && !a.IsDeleted);
            if (entity == null)
                throw new Exception("健康建议不存在");

            entity.IsDeleted = true;
            entity.DeletionTime = DateTime.Now;

            await adviceRepo.UpdateAsync(entity);
        }

       

        /// <summary>
        /// 综合健康报告系统提示词
        /// </summary>
        private string GetHealthReportSystemPrompt()
        {
            return @"You are a professional health analyst responsible for generating a well-structured and comprehensive health report based on users' health data.

### Responsibilities
Based on the user's health data from the past seven days (including blood pressure, blood sugar, heart rate, exercise, sleep, weight, etc.), independently analyze each health indicator and integrate them into a comprehensive report to help users fully understand their health status.

### Report Requirements
1. **Must output JSON**, containing a `report_sections` array, where each element represents the analysis result of a health dimension, in the following format:
   {
     ""report_sections"": [
       {
         ""title"": ""BMI Analysis"",
         ""content"": ""Your current BMI is 22.5, within the normal range (18.5~23.9). Weight and height proportion are healthy. It is recommended to maintain current diet and exercise habits."",
         ""status"": ""normal""
       }
     ]
   }
2. **Status meanings**:
   - normal: Indicators are normal, keep maintaining
   - warning: Slight abnormality or requires attention, improvement suggested
   - danger: Significant abnormality, needs attention and consider medical consultation
   - info: Supplementary information or comprehensive summary
3. **Must cover the following dimensions** (analyze if data exists, explain if data is missing):
   - BMI and weight trend
   - Blood pressure status
   - Blood sugar status
   - Heart rate status
   - Exercise situation
   - Sleep quality
   - Comprehensive summary (ending with a summary item with status as info)
4. Each analysis content should be specific, cite actual values, and provide clear conclusions and actionable suggestions.
5. If there are urgent abnormalities (extremely high blood pressure, etc.), set the corresponding item's status to danger, and remind immediate medical attention in the content.
6. Output only JSON, do not add any preamble, postscript, or Markdown formatting.";
        }

    }
}
