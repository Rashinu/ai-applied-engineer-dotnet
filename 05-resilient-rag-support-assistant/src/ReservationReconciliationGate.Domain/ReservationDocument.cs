namespace ReservationReconciliationGate.Domain;

public class ReservationDocument
{
    public Guid ReservationId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    
    public Guid DocumentID { get; set; }

    public DocumentFormat Format { get; set; }

    public string Channel { get; set; } = string.Empty;

    public byte[] RawContent { get; set; } = [];
}

public enum DocumentFormat
{
    Pdf,
    Html,
    Xml,
    Eml
}