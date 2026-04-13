using HealthPilot.Domain.Shared.Common.Result;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Shared.Exceptions
{
    /// <summary>
    /// 定业务异常类
    /// </summary>
    public class ValidationException : BusinessException
    {
        public List<string> Errors { get; }

        public ValidationException(string message, List<string> errors = null)
        : base("400", message)
        {
            Errors = errors ?? new List<string>();
        }

        public ValidationException(List<string> errors)
            : base("400", "Verification failed")
        {
            Errors = errors;
        }


    }
}
