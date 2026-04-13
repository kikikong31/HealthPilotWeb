using HealthPilot.Domain.Entities.Users;
using HealthPilot.Domain.Shared.Enums;
using HealthPilot.Domain.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Domain.Repository;
using Youshow.Ace.Domain.Services;

namespace HealthPilot.Domain.Managers
{
    public class UserManager : DomainServicer
    {
        public IRepository<User> userRepo { get; set; }


        /// <summary>
        /// 判断是否重复账号或邮箱
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<bool> HasUserNoAsync(string userName, string email)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email)) throw new ArgumentNullException("The account or email cannot be empty！");
            return await userRepo.AnyAsync(m => m.UserName == userName || m.Email == email);
        }



        /// <summary>
        /// 获取登录用户
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="passWord"></param>
        /// <param name="loginType"></param>
        /// <returns></returns>
        /// <exception cref="BusinessException"></exception>
        public async Task<User> GetLoginUserAsync(string userName, string passWord, LoginType loginType)
        {
            var user = loginType switch
            {
                LoginType.Email => await userRepo.Include(m => m.Profile).Where(m => m.Email == userName).FirstOrDefaultAsync(),
                _ => await userRepo.Include(m => m.Profile).Where(m => m.UserName == userName).FirstOrDefaultAsync()
            };

            if (user != null)
            {
                var isPwdRight = await IsPasswordRight(passWord, user.Password);
                if (!isPwdRight) throw new BusinessException("Incorrect password！");

                return user;
            }


            // 未查询到数据，报异常
            throw new BusinessException("The account or email does not exist");

        }

        /// <summary>
        /// 获取当前用户信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<User> GetCurrentUserAsync(string userId)
        {
            return await userRepo.Include(m => m.Profile).Where(m => m.Id == userId).FirstAsync();
        }

        public async Task<bool> IsPasswordRight(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task AddUserAsync(User entity)
        {
            await userRepo.InsertAsync(entity);
        }
    }
}
