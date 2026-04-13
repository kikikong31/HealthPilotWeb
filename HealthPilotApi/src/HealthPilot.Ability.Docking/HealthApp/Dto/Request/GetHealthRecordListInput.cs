using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Ability.Docking.HealthApp.Dto.Request
{
    /// <summary>
    /// 健康记录分页查询请求参数
    /// </summary>
    public class GetHealthRecordListInput
    {
        /// <summary>
        /// 开始日期，可选
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// 结束日期，可选
        /// </summary>
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// 页码，从 1 开始
        /// </summary>
        public int Page { get; set; } = 1;

        /// <summary>
        /// 每页条数
        /// </summary>
        public int PageSize { get; set; } = 10;
    }
}
