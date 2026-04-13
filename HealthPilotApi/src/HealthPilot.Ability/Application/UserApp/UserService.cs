using Amazon.Runtime.Internal.Transform;
using AutoMapper;
using HealthPilot.Ability.Docking.HealthApp.Dto.Request;
using HealthPilot.Ability.Docking.HealthApp.Dto.Response;
using HealthPilot.Ability.Docking.UserApp;
using HealthPilot.Ability.Docking.UserApp.Dto.Request;
using HealthPilot.Ability.Docking.UserApp.Dto.Response;
using HealthPilot.Domain.Entities.UserHealth;
using HealthPilot.Domain.Entities.Users;
using HealthPilot.Domain.Managers;
using HealthPilot.Domain.Shared.Enums;
using HealthPilot.EntityFrameworkCore.Migrations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Youshow.Ace.Ability;
using Youshow.Ace.AspNetCore.Jwt;
using Youshow.Ace.Domain.Repository;

namespace HealthPilot.Ability.Application.UserApp
{
    /// <summary>
    /// 用户服务
    /// </summary>
    public class UserService : AbilityServicer, IUserService
    {
        private readonly IMapper _mapper;

        public UserManager UserMgr { get; set; }

        public IJwtManager jwtManager { get; set; }

        public IRepository<HealthAdvice> adviceRepo { get; set; }
        public IRepository<HealthRecord> recordRepo { get; set; }
        public IRepository<UserProfile> profileRepo { get; set; }

        public ICurrentClaims CurrentClaims { get; set; }
        public UserService(IMapper mapper)
        {
            _mapper = mapper;
        }

       
       
        

        /// <summary>
        /// 用户注册
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> RegistUserAsync(UserCreateRequest request)
        {
            // 通过领域服务判断是否已存在UserNo
            if (!await UserMgr.HasUserNoAsync(request.UserName, request.Email))
            {
                var user = _mapper.Map<UserCreateRequest, User>(request);

                user.CreateUser(user);

                await UserMgr.AddUserAsync(user);
            }

            return true;
        }



        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<string> CheckLoginAsync(LoginRequest request)
        {
            var loginType = GetLoginType(request.userName);


            var user = await UserMgr.GetLoginUserAsync(request.userName, request.passWord, loginType);

            var token = jwtManager.CreateToken(new JwtModelClaim(user.Id)
            {
                UserName = user.UserName,
                Email = user.Email,
                HeadUrl = user.HeadUrl,
                UserId = user.Id,
                Name = user.Profile?.Name ?? "",
                Age = user.Profile?.Age ?? 0,
                Gender = user.Profile?.Gender ?? 0,
                Phone = user.Profile?.Phone ?? ""
            });
            return token;
        }


        public async Task ResetPwd(string pwd, string userName)
        {
            await UserMgr.userRepo.UpdateAsync(m => m.UserName == userName, new
            {
                Password = BCrypt.Net.BCrypt.HashPassword(pwd)
            });
        }

        /// <summary>
        /// 获取用户完整信息
        /// </summary>
        /// <returns></returns>
        [Authorize]
        public async Task<UserDto> GetUserInfoAsync()
        {
            var userId = CurrentClaims["UserId"];

            var user = await UserMgr.GetCurrentUserAsync(userId);

            var result = _mapper.Map<UserDto>(user);

            return result;
        }

        /// <summary>
        /// 更新用户信息（邮箱、档案等）
        /// </summary>
        [Authorize]
        [HttpPut]
        public async Task UpdateUserInfoAsync([FromBody] UpdateUserInfoRequest request)
        {
            var userId = CurrentClaims["UserId"];

            var user = await UserMgr.GetCurrentUserAsync(userId);
            if (user == null)
                throw new Exception("User does not exist");


            // 更新 User 表：Email
            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                user.Email = request.Email;
                user.LastModificationTime = DateTime.Now;

            }

            // 更新 UserProfile 表：Name, Phone, Gender, Age, Height, Weight
                if (request.Name != null) user.Profile.Name = request.Name;
                if (request.Phone != null) user.Profile.Phone = request.Phone;
            user.Profile.Gender = ParseGender(request.Gender);
            user.Profile.Age = request.Age;
            user.Profile.Height = request.Height;
            user.Profile.Weight = request.Weight;
            user.Profile.LastModificationTime = DateTime.Now;
                await UserMgr.userRepo.UpdateAsync(user);
            
        }

        private static Gender? ParseGender(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.ToLowerInvariant() switch
            {
                "male" => Gender.Male,
                "female" => Gender.Female,
                "other" => Gender.Other,
                _ => null
            };
        }

        private LoginType GetLoginType(string loginNo)
        {
            Regex regexEmail = new Regex("^(([^<>()[\\]\\.,;:\\s@\"]+(\\.[^<>()[\\]\\.,;:\\s@\"]+)*)|(\".+\"))@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\])|(([a-zA-Z\\-0-9]+\\.)+[a-zA-Z]{2,}))$");
            if (regexEmail.IsMatch(loginNo))
            {
                return LoginType.Email;
            }
            return LoginType.UserName;
        }
    }
}
