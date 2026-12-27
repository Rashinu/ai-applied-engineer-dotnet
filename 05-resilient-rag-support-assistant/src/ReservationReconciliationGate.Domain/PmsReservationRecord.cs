namespace ReservationReconciliationGate.Domain;

public class PmsReservationRecord
{
    public Guid ReservationId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime ReservationDate { get; set; }
    
    public Guid DocumentID { get; set; }

    public string RoomType { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public string SpecialRequests { get; set; } = string.Empty;

    public string ReservationStatus { get; set; } = string.Empty;

    public DateTime CheckInDate { get; set; }

    public DateTime CheckOutDate { get; set; }

    public int GuestCount { get; set; }

    public string[] Persons { get; set; } = Array.Empty<string>();

    public PmsReservationRecord(Guid reservationId, string customerName, DateTime reservationDate, Guid documentID, string roomType, decimal price, string paymentStatus, string specialRequests, string reservationStatus, DateTime checkInDate, DateTime checkOutDate, int guestCount, string[] persons)
    {
        ReservationId = reservationId;
        CustomerName = customerName;
        ReservationDate = reservationDate;
        DocumentID = documentID;
        RoomType = roomType;
        Price = price;
        PaymentStatus = paymentStatus;
        SpecialRequests = specialRequests;
        ReservationStatus = reservationStatus;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
        GuestCount = guestCount;
        Persons = persons ?? Array.Empty<string>();
    }
}