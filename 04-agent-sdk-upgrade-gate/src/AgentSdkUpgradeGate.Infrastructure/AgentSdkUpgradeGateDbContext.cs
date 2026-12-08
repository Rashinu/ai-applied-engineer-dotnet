using Microsoft.EntityFrameworkCore;
using AgentSdkUpgradeGate.Domain;

namespace AgentSdkUpgradeGate.Infrastructure;

public class AgentSdkUpgradeGateDbContext : DbContext
{
    public AgentSdkUpgradeGateDbContext(DbContextOptions<AgentSdkUpgradeGateDbContext> options) : base(options)
    {
    }

    public DbSet<SdkVersionContract> SdkVersionContracts { get; set; }
    public DbSet<BehavioralTrace> BehavioralTraces { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // EF Core, "Id" ya da "<SınıfAdı>Id" adlı alanları otomatik birincil anahtar sayar.
        // ContractId/TraceId bu kalıba uymadığı için açıkça belirtmemiz gerekiyor
        // (Proje 3'teki SignalId/IncidentId ile aynı durum).
        modelBuilder.Entity<SdkVersionContract>().HasKey(c => c.ContractId);
        modelBuilder.Entity<BehavioralTrace>().HasKey(t => t.TraceId);
    }
}
