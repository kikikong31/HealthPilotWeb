
using HealthPilot.Domain.Shared.Common.Result;
using HealthPilot.Domain.Shared.Exceptions;

namespace HealthPilot.Web.Middlewares
{
    /// <summary>
    /// 全局异常处理
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (BusinessException ex)
            {
                await HandleExceptionAsync(context, ex);
            }
            catch (ArgumentException ex)
            {
                var typeName = ex.GetType().Name;

                await HandleExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 200;

            var result = new ApiResult
            {
                Success = false,
                Code = "SYSTEM_ERROR",
                Message = ex.Message
            };

            await context.Response.WriteAsJsonAsync(result);
        }

        private static async Task HandleExceptionAsync(HttpContext context, ArgumentException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = 200;

            var result = new ApiResult
            {
                Success = false,
                Code = "PARAMETER_ERROR",
                Message = ex.Message
            };

            await context.Response.WriteAsJsonAsync(result);
        }
    }
}
