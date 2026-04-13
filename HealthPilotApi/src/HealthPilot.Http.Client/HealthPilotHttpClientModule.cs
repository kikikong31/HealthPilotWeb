using HealthPilot.Ability.Docking;
using Microsoft.Extensions.DependencyInjection;
using Youshow.Ace.Http.Client;
using Youshow.Ace.Modularity;

namespace HealthPilot.Http.Client;
[RelyOn(
        typeof(AceHttpClientModule)
)]
public class HealthPilotHttpClientModule : AceModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAceHttpClient(opt =>
        {
           opt.AddRemoteModule<HealthPilotAbilityDockingModule>("Default");
        });
    }

}
