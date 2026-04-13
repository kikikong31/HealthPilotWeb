using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Response
{
    /// <summary>
    /// DTO 用于反序列化建议项
    /// </summary>
    public class AdviceItemDto
    {
        public string type { get; set; }
        public string title { get; set; }
        public string content { get; set; }
        public string priority { get; set; }
    }
}
