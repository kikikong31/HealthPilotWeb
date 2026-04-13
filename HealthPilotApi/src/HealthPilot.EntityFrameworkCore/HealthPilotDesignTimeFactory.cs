using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Youshow.Ace.EntityFrameworkCore;
using Youshow.Ace.EntityFrameworkCore.MySql;

namespace HealthPilot.EntityFrameworkCore
{
    public class HealthPilotDesignTimeFactory : AceMySqlDesignTimeDbContextFactory<HealthPilotDbContext>
{
    public override AceDesignTimeDbContextOptions Options => new()
    {
        StartupProjectPath = @"../HealthPilot.Web" //appsetting.json所在目录
    };
}
}
