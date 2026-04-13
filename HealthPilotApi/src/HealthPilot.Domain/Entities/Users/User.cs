using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Domain.Models;

namespace HealthPilot.Domain.Entities.Users
{
    public class User : AuditedEntity<string>
    {
        public User(string id) : base(id)
        {
            Id = id;
        }

        public User()
        {

        }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public string HeadUrl { get; set; }

        public bool IsActive { get; set; }
        public UserProfile Profile { get; set; }


        public void CreateUser(User user)
        {
            IsActive = true;
            RandomHeadUrl();
            Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            this.Profile = new(user.Id);
        }

        /// <summary>
        /// 创建随机头像
        /// </summary>
        public void RandomHeadUrl()
        {
            this.HeadUrl = $"http://localhost:5251/avatar{new Random().Next(1, 9)}.webp";
        }
    }
}
