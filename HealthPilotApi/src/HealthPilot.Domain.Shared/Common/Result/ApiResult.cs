using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthPilot.Domain.Shared.Common.Result
{
    public class ApiResult
    {
        public bool Success { get; set; }
        public string Code { get; set; } = "0";
        public string Message { get; set; } = "OK";


        public static ApiResult Ok()
        {
            return new ApiResult
            {
                Success = true
            };
        }

        public static ApiResult Fail(string code, string message)
        {
            return new ApiResult
            {
                Success = false,
                Code = code,
                Message = message
            };
        }
    }

    public class ApiResult<T> : ApiResult
    {
        public T? Data { get; set; }

        public static ApiResult<T> Ok(T data) => new()
        {
            Success = true,
            Data = data
        };

        public static ApiResult<T> Fail(string code, string message) => new()
        {
            Success = false,
            Code = code,
            Message = message
        };
    }
}
