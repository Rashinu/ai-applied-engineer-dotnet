namespace ReservationReconciliationGate.Domain;

public class ExtractedReservationData
{
    public required string CustomerName { get; set; }
    public required DateTime ReservationDate { get; set; }

    public required Guid DocumentID { get; set; }

    public required string RoomType { get; set; }

    public required decimal Price { get; set; }

    public required string PaymentStatus { get; set; }
    
    public required string SpecialRequests { get; set; }

    public required string ReservationStatus { get; set; }

    public required DateTime CheckInDate { get; set; }

    public required DateTime CheckOutDate { get; set; }

    public required int GuestCount { get; set; }

    public string[] Persons { get; set; } = Array.Empty<string>();
}