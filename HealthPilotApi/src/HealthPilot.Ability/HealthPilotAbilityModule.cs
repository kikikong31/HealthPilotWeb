using HealthPilot.Ability.Application.HealthApp;
using HealthPilot.Ability.Application.UserApp;
using HealthPilot.Ability.Docking;
using HealthPilot.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Youshow.Ace.Ability;
using Youshow.Ace.AspNetCore.Jwt;
using Youshow.Ace.Logger;
using Youshow.Ace.Modularity;

namespace HealthPilot.Ability;
[RelyOn(

    typeof(AceAbilityModule),
        typeof(AceAspNetCoreJwtModule),
    typeof(AceLoggerModule),
    typeof(HealthPilotAbilityDockingModule),
    typeof(HealthPilotEntityFrameworkCoreModule)
)]
public class HealthPilotAbilityModule : AceModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var services = context.Services;
        services.AddAceLogger(
            opt => opt.UseFile()
                    .UseElasticSearch(false)
        );

        // 添加jwt服务
        // 添加jwt服务
        context.Services.AddJwtAuthentication(opt =>
        {
            // 自定义消息处理中间件方案
            opt.AceAuthorizationMiddlewareResultOptionsBuilder = opts =>
            {
                opts.ChallengedResult = new ChallengedResult
                {
                    // 可以自定义配置Jwt鉴权未通过时的状态码和消息
                    Message = "测试，鉴权未通过",
                    StatusCode = 401,
                    // 也可以完全重写相关处理方法，注意！定义了CustomeHandler 后，上面的 StatusCode 和 Message 的配置就起不到作用了
                    CustomeHandler = async (context, policy) =>
                    {
                        var payload = new
                        {
                            message = "测试，鉴权未通过",
                            code = "403",
                            success = false
                        };
                        context.Response.ContentType = "application/json";
                        context.Response.StatusCode = StatusCodes.Status203NonAuthoritative;
                        await context.Response.WriteAsJsonAsync(payload);
                    }
                };
            };
        });
        services.AddAutoMapper(cfg => { }, typeof(UserAppProfile), typeof(HealthMappingProfile));
    }
}
