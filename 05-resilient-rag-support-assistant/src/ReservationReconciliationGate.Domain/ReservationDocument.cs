namespace ReservationReconciliationGate.Domain;

public class ReservationDocument
{
    public Guid ReservationId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    
    public Guid DocumentID { get; set; }
}