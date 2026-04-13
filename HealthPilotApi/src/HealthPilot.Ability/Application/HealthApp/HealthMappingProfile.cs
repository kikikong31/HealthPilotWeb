using AutoMapper;
using HealthPilot.Ability.Docking.HealthApp.Dto.Response;
using HealthPilot.Domain.Entities.UserHealth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Application.HealthApp
{
    public class HealthMappingProfile : Profile
    {
        public HealthMappingProfile()
        {
            // HealthRecord -> HealthRecordDto
            CreateMap<HealthRecord, HealthRecordDto>()
                .ForMember(dest => dest.Date,
                    opt => opt.MapFrom(src => src.RecordDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => src.CreationTime.ToString("yyyy-MM-ddTHH:mm:ss")))
                // 血压：两个字段都有值才映射，否则为 null
                .ForMember(dest => dest.BloodPressure, opt => opt.MapFrom(src =>
                    src.BloodPressureSystolic.HasValue && src.BloodPressureDiastolic.HasValue
                        ? new BloodPressureDto
                        {
                            Systolic = src.BloodPressureSystolic.Value,
                            Diastolic = src.BloodPressureDiastolic.Value
                        }
                        : null))
                // 运动：时长和类型都有值才映射
                .ForMember(dest => dest.Exercise, opt => opt.MapFrom(src =>
                    src.ExerciseDuration.HasValue && !string.IsNullOrEmpty(src.ExerciseType)
                        ? new ExerciseDto
                        {
                            Duration = src.ExerciseDuration.Value,
                            Type = src.ExerciseType,
                            Calories = src.Calories
                        }
                        : null))
                // 睡眠：时长和质量都有值才映射
                .ForMember(dest => dest.Sleep, opt => opt.MapFrom(src =>
                    src.SleepDuration.HasValue && !string.IsNullOrEmpty(src.SleepQuality)
                        ? new SleepDto
                        {
                            Duration = src.SleepDuration.Value,
                            Quality = src.SleepQuality
                        }
                        : null));

            // HealthAdvice -> HealthAdviceDto
            // CreatedAt 使用友好时间格式，必须在内存中计算，不能在 EF Core 查询中使用
            CreateMap<HealthAdvice, HealthAdviceDto>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => FormatCreatedAt(src.CreationTime)));

            CreateMap<HealthRecord, HealthRecordDto>()
                .ForMember(dest => dest.Date,
                    opt => opt.MapFrom(src => src.RecordDate.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => src.CreationTime.ToString("yyyy-MM-ddTHH:mm:ss")))
                .ForMember(dest => dest.BloodPressure, opt => opt.MapFrom(src =>
                    src.BloodPressureSystolic.HasValue && src.BloodPressureDiastolic.HasValue
                        ? new BloodPressureDto { Systolic = src.BloodPressureSystolic.Value, Diastolic = src.BloodPressureDiastolic.Value }
                        : null))
                .ForMember(dest => dest.Exercise, opt => opt.MapFrom(src =>
                    src.ExerciseDuration.HasValue && !string.IsNullOrEmpty(src.ExerciseType)
                        ? new ExerciseDto { Duration = src.ExerciseDuration.Value, Type = src.ExerciseType, Calories = src.Calories }
                        : null))
                .ForMember(dest => dest.Sleep, opt => opt.MapFrom(src =>
                    src.SleepDuration.HasValue && !string.IsNullOrEmpty(src.SleepQuality)
                        ? new SleepDto { Duration = src.SleepDuration.Value, Quality = src.SleepQuality }
                        : null));
            CreateMap<HealthAdvice, HealthRecordDto>();
        }

        /// <summary>
        /// 将时间格式化为友好显示
        /// 此方法只能在内存中调用，不能用于 EF Core 查询表达式
        /// </summary>
        private static string FormatCreatedAt(DateTime creationTime)
        {
            var diff = DateTime.Now - creationTime;
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes}分钟前";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours}小时前";
            if (diff.TotalDays < 2) return "昨天";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays}天前";
            return creationTime.ToString("yyyy-MM-dd");
        }
    }
}
