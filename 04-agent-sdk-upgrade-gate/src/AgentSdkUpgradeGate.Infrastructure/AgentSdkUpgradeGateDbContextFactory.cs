using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AgentSdkUpgradeGate.Infrastructure;

public class AgentSdkUpgradeGateDbContextFactory : IDesignTimeDbContextFactory<AgentSdkUpgradeGateDbContext>
{
    public AgentSdkUpgradeGateDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AgentSdkUpgradeGateDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres");

        return new AgentSdkUpgradeGateDbContext(optionsBuilder.Options);
    }
}
