using System;

namespace HealthPilot.Ability.Docking.UserApp.Dto.Request
{
    /// <summary>
    /// 更新用户信息请求
    /// </summary>
    public class UpdateUserInfoRequest
    {
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 性别：male | female | other
        /// </summary>
        public string Gender { get; set; }

        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }

        /// <summary>
        /// 身高（cm）
        /// </summary>
        public decimal? Height { get; set; }

        /// <summary>
        /// 体重（kg）
        /// </summary>
        public decimal? Weight { get; set; }
    }
}
