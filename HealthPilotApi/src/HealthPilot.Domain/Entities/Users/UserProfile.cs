using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Youshow.Ace.Domain.Models;

namespace HealthPilot.Domain.Entities.Users
{
    /// <summary>
    /// 用户个人信息
    /// </summary>
    public class UserProfile : AuditedEntity<string>
    {
        public UserProfile(string id) : base(id)
        {
            Id = id;
        }

        public string? Name { get; set; }
        public int? Age { get; set; }
        public Gender? Gender { get; set; }
        public string? Phone { get; set; }
        /// <summary>
        /// 身高（cm）
        /// </summary>
        public decimal? Height { get; set; }
        /// <summary>
        /// // 体重（kg）
        /// </summary>
        public decimal? Weight { get; set; }

        /// <summary>
        /// 反向导航属性，序列化时忽略以避免循环引用
        /// </summary>
        //[JsonIgnore]
        public User User { get; set; }
    }
    public enum Gender
    {
        /// <summary>
        /// 男
        /// </summary>
        Male = 0,
        /// <summary>
        /// 女
        /// </summary>
        Female = 1,
        /// <summary>
        /// 其他
        /// </summary>
        Other = 2
    }


}
