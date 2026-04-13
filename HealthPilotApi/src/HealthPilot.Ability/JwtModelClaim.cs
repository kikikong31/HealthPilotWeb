using HealthPilot.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.AspNetCore.Jwt;

namespace HealthPilot.Ability
{
    public class JwtModelClaim : ModelClaimValue<string>
    {
        public JwtModelClaim(string userId) : base(userId)
        {
        }

        public string UserId { get; set; }
        public string UserName { get; set; }

        public string Email { get; set; }
        public string HeadUrl { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; }
        public Gender? Gender { get; set; }
        public string? Phone { get; set; }
    }
}
