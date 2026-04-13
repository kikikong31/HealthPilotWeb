using HealthPilot.Domain.Shared.Common.Result;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HealthPilot.Web.Filters
{

    /// <summary>
    /// 全局 Result Filter
    /// </summary>
    public class ApiResultFilter : IAsyncResultFilter
    {
        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            // 已经是 ApiResult，不再包装
            if (context.Result is ObjectResult objectResult &&
                objectResult.Value is ApiResult)
            {
                await next();
                return;
            }

            // 处理 ObjectResult
            if (context.Result is ObjectResult result)
            {
                context.Result = new ObjectResult(
                    ApiResult<object?>.Ok(result.Value)
                )
                {
                    StatusCode = result.StatusCode
                };
            }

            // 处理 EmptyResult / void
            else if (context.Result is EmptyResult)
            {
                context.Result = new ObjectResult(ApiResult.Ok());
            }
            // 处理 ContentResult（string）
            else if (context.Result is ContentResult content)
            {
                context.Result = new ObjectResult(
                    ApiResult<string>.Ok(content.Content)
                );
            }

            await next();
        }
    }
}
