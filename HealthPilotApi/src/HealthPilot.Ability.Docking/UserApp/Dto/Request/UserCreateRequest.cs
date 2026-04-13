using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.UserApp.Dto.Request
{
    /// <summary>
    /// 注册请求体
    /// </summary>
    public class UserCreateRequest
    {
        [Required(ErrorMessage = "UserName不能为空")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "email不能为空")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password不能为空")]
        public string Password { get; set; }

    }
}
