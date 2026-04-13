using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.UserApp.Dto.Response
{
    /// <summary>
    /// 用户数据传输对象（用于 API 返回，避免循环引用）
    /// </summary>
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string HeadUrl { get; set; }
        public UserProfileDto? Profile { get; set; }
    }

    /// <summary>
    /// 用户个人信息数据传输对象
    /// </summary>
    public class UserProfileDto
    {
        public string Id { get; set; } = string.Empty;
        public string? Name { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; } // 枚举转字符串
        public string? Phone { get; set; }
        public decimal? Height { get; set; }
        public decimal? Weight { get; set; }
    }
}
