using HealthPilot.Ability;
using HealthPilot.Http.Client;
using HealthPilot.Web.Middlewares;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Youshow.Ace;
using Youshow.Ace.AspNetCore.Web;
using Youshow.Ace.AspNetCore.Web.Conventions;
using Youshow.Ace.Modularity;

namespace HealthPilot.Web
{
    [RelyOn(
        typeof(AceAspNetCoreWebModule),
        typeof(HealthPilotHttpClientModule),
        typeof(HealthPilotAbilityModule)
    )]
    public class HealthPilotWebModule : AceModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            // Add services to the container.
            context.Services.AddControllers(opt =>
            {
                opt.Filters.Add<Filters.ApiResultFilter>();
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            context.Services.AddEndpointsApiExplorer();
            context.Services.AddCors(c => c.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
            context.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("HealthPilot", new OpenApiInfo { Title = "HealthPilot.Web", Version = "v1" });
                //再swagger中显示Application中暴露的接口
                c.DocInclusionPredicate((docName, description) => true);
                //添加安全定义
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT授权(数据将在请求头中进行传递)直接在下面框中输入Bearer {token}(注意两者之间是一个空格)",
                    Name = "Authorization", //jwt默认的参数名称
                    In = ParameterLocation.Header, //jwt默认存放Authorization信息的位置(请求头中)
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                //添加安全要求
                c.AddSecurityRequirement(new OpenApiSecurityRequirement {
                    {
                        new OpenApiSecurityScheme {
                            Reference = new OpenApiReference {
                                //参考类型为SecurityScheme
                                Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                            }
                        }, new string[] { }
                    }
                });
            });
            Configure<AceAspNetCoreWebOptions>(opt =>
            {
                opt.Create<HealthPilotAbilityModule>();
            });
        }
        public override void OnApplicationInitialization(ApplicationInitializationContext context)
        {
            var app = context.GetWebApplication();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/HealthPilot/swagger.json", "HealthPilot.Web v1"));
            }

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            // 如果目录不存在则创建
            var staticRoot = Path.Combine(AppContext.BaseDirectory, "uploads");
            if (!Directory.Exists(staticRoot)) Directory.CreateDirectory(staticRoot);
            app.UseFileServer(new FileServerOptions
            {
                RequestPath = "",
                FileProvider = new PhysicalFileProvider(staticRoot)
            });

            app.UseAuthorization();

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.MapControllers();
        }
    }
}
