using Youshow.Ace.Domain;
using Youshow.Ace.Modularity;

namespace HealthPilot.Domain;
[RelyOn(
    typeof(AceDomainModule)
)]
public class HealthPilotDomainModule : AceModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var services = context.Services;


    }
}
