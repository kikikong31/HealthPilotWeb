using Microsoft.Extensions.DependencyInjection;
using HealthPilot.Domain;
using Youshow.Ace.EntityFrameworkCore;
using Youshow.Ace.Modularity;

namespace HealthPilot.EntityFrameworkCore;
[RelyOn(
    typeof(AceEntityFrameworkCoreModule),
    typeof(HealthPilotDomainModule)
)]
public class HealthPilotEntityFrameworkCoreModule : AceModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAceDbContext<HealthPilotDbContext>(opts=>
        {
            opts.AddDefaultRepositories(true);
        });
        Configure<AceDbContextOptions>(opts=>{
            opts.UseMySQL();
        });
    }
}
