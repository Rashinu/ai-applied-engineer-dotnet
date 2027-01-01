namespace ReservationReconciliationGate.Domain;

public class ExtractionEvidence
{
    public Guid EvidenceId { get; set; }

    public required Guid DocumentID { get; set; }

    public required string FieldName { get; set; }

    public required string SourceQuote { get; set; }
}
