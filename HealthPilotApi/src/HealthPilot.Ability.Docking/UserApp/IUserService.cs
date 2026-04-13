using HealthPilot.Ability.Docking.UserApp.Dto.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Ability.Services;

namespace HealthPilot.Ability.Docking.UserApp
{
    public interface IUserService : IAbilityServicer
    {
        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<bool> RegistUserAsync(UserCreateRequest request);
        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<string> CheckLoginAsync(LoginRequest request);

        /// <summary>
        /// 更新用户信息（邮箱、档案等）
        /// </summary>
        Task UpdateUserInfoAsync(UpdateUserInfoRequest request);
    }
}
