using HealthPilot.Domain.Shared.Common.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Shared.Exceptions
{
    public class BusinessException : Exception
    {
        public string ErrorCode { get; }
        public bool Success => false;


        // 默认错误码
        public BusinessException(string code = "500", string message = "Business operation failed")
            : base(message)
        {
            ErrorCode = code;
        }

        public BusinessException(string message) : base(message)
        {
            ErrorCode = "200";
        }

        public BusinessException(string code, string message, Exception innerException)
       : base(message, innerException)
        {
            ErrorCode = code;
        }

        // 转换为 ApiResult 的方法
        public virtual ApiResult ToApiResult()
        {
            return new ApiResult
            {
                Success = false,
                Code = ErrorCode,
                Message = Message
            };
        }

        public virtual ApiResult<T> ToApiResult<T>()
        {
            return new ApiResult<T>
            {
                Success = false,
                Code = ErrorCode,
                Message = Message
            };
        }
    }
}
