using HealthPilot.Domain.Entities.Evaluation;
using HealthPilot.Domain.Entities.UserHealth;
using HealthPilot.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youshow.Ace.Data;
using Youshow.Ace.EntityFrameworkCore;

namespace HealthPilot.EntityFrameworkCore
{
    [ConnectionStringName("Default")]
    public class HealthPilotDbContext : AceDbContext<HealthPilotDbContext>
    {
        public HealthPilotDbContext(DbContextOptions<HealthPilotDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 配置 User 实体
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
            .HasMaxLength(128)  // 设置最大长度
            .IsRequired();

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                // 配置一对一关系（User 是主表，UserProfile 是从表）
                entity.HasOne(u => u.Profile)
          .WithOne(p => p.User)
          .HasForeignKey<UserProfile>(p => p.Id) // 共享主键
          .OnDelete(DeleteBehavior.Cascade);
            });

            // 配置 UserProfile 实体
            modelBuilder.Entity<UserProfile>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
          .HasMaxLength(128)  // 设置最大长度
          .IsRequired();


                entity.Property(e => e.Name)
                    .HasMaxLength(200);

                entity.Property(e => e.Phone)
                    .HasMaxLength(20);

                entity.Property(e => e.Height)
                    .HasPrecision(5, 2); // 精度设置，例如 180.50

                entity.Property(e => e.Weight)
                    .HasPrecision(5, 2); // 精度设置，例如 70.50


            });


            // 配置 HealthRecord 实体
            modelBuilder.Entity<HealthRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
          .HasMaxLength(128)  // 设置最大长度
          .IsRequired();

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.RecordDate)
                    .IsRequired();

                entity.Property(e => e.BloodSugar)
                    .HasPrecision(4, 1);

                entity.Property(e => e.SleepDuration)
                    .HasPrecision(4, 1);

                entity.Property(e => e.Weight)
                    .HasPrecision(5, 1);

                entity.Property(e => e.Calories)
                    .HasPrecision(8, 2);

                entity.Property(e => e.ExerciseType)
                    .HasMaxLength(50);

                entity.Property(e => e.SleepQuality)
                    .HasMaxLength(20);

                entity.Property(e => e.Notes)
                    .HasMaxLength(500);

                // 配置多对一关系：HealthRecord -> User
                entity.HasOne(h => h.User)
                    .WithMany()
                    .HasForeignKey(h => h.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // 可选：同一用户同一天只允许一条记录时可加唯一索引
                // entity.HasIndex(e => new { e.UserId, e.RecordDate }).IsUnique();
            });

            // 配置 HealthAdvice 实体
            modelBuilder.Entity<HealthAdvice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
           .HasMaxLength(128)  // 设置最大长度
           .IsRequired();

                entity.Property(e => e.UserId)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Content)
                    .IsRequired()
                    .HasMaxLength(2000);

                entity.Property(e => e.Priority)
                    .IsRequired()
                    .HasMaxLength(20);

                // 配置多对一关系：HealthAdvice -> User
                entity.HasOne(a => a.User)
                    .WithMany()
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SCL90TestRecord>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id)
          .HasMaxLength(128)  // 设置最大长度
          .IsRequired();

                entity.Property(e => e.UserId).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Analysis).HasMaxLength(2000);
                entity.Property(e => e.AvgAnalysis).HasMaxLength(2000);
                entity.Property(e => e.AverageScore).HasPrecision(5, 2);
                entity.Property(e => e.GroupedQuesJson).HasColumnType("longtext");
                entity.Property(e => e.QuestionArrJson).HasColumnType("longtext");

                entity.HasOne(r => r.User)
                    .WithMany()
                    .HasForeignKey(r => r.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

