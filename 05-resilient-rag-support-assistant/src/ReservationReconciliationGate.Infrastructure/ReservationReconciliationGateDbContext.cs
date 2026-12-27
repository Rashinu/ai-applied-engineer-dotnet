using Microsoft.EntityFrameworkCore;
using ReservationReconciliationGate.Domain;

namespace ReservationReconciliationGate.Infrastructure;

public class ReservationReconciliationGateDbContext : DbContext
{
    public ReservationReconciliationGateDbContext(DbContextOptions<ReservationReconciliationGateDbContext> options)
        : base(options)
    {
    }

    public DbSet<ReservationDocument> ReservationDocuments => Set<ReservationDocument>();
    public DbSet<ExtractedReservationData> ExtractedReservationData => Set<ExtractedReservationData>();
    public DbSet<PmsReservationRecord> PmsReservationRecords => Set<PmsReservationRecord>();
    public DbSet<ReconciliationResult> ReconciliationResults => Set<ReconciliationResult>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReservationDocument>().HasKey(d => d.DocumentID);
        modelBuilder.Entity<ExtractedReservationData>().HasKey(e => e.DocumentID);
        modelBuilder.Entity<PmsReservationRecord>().HasKey(p => p.ReservationId);
        modelBuilder.Entity<ReconciliationResult>().HasKey(r => r.ResultId);
    }
}
