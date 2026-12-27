namespace ReservationReconciliationGate.Domain;

public class ReconciliationResult
{
   public Guid ResultId { get; set; }

   public Guid ReservationId { get; set; }

   public string FieldName { get; set; } = string.Empty;

   public string DocumentValue { get; set; } = string.Empty;

   public string PmsValue { get; set; } = string.Empty;

   public bool IsMatch { get; set; }

   public string? Explanation { get; set; }
}