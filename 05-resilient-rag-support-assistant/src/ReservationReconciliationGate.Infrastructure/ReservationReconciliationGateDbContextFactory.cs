using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ReservationReconciliationGate.Infrastructure;

public class ReservationReconciliationGateDbContextFactory : IDesignTimeDbContextFactory<ReservationReconciliationGateDbContext>
{
    public ReservationReconciliationGateDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ReservationReconciliationGateDbContext>();
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5436;Database=reconciliationgatedb;Username=postgres;Password=postgres");

        return new ReservationReconciliationGateDbContext(optionsBuilder.Options);
    }
}
