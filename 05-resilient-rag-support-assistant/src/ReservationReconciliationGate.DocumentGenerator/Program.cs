using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using ReservationReconciliationGate.Domain;
using ReservationReconciliationGate.Infrastructure;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

Console.WriteLine("TODO: Faz 3 — doküman üretimi henüz yazılmadı.");


QuestPDF.Settings.License = LicenseType.Community;



var optionsBuilder = new DbContextOptionsBuilder<ReservationReconciliationGateDbContext>();
optionsBuilder.UseNpgsql(
    "Host=localhost;Port=5436;Database=reconciliationgatedb;Username=postgres;Password=postgres");

var db = new ReservationReconciliationGateDbContext(optionsBuilder.Options);


var reservation1 = new SyntheticReservation(Guid.NewGuid(), "Ahmet Yılmaz", "Deluxe Oda", 1500m, DateTime.Today, DateTime.Today.AddDays(3), 2, "Booking.com");
byte[] GeneratePdf(SyntheticReservation r)
{
   return Document.Create(container =>
   {
       container.Page(page =>
       {
              page.Size(PageSizes.A4);
              page.Margin(2, Unit.Centimetre);
              page.PageColor(Colors.White);
              page.DefaultTextStyle(x => x.FontSize(20));
    
              page.Header()
                .Text($"Reservation Confirmation for {r.CustomerName}")
                .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);
    
              page.Content()
                .PaddingVertical(1, Unit.Centimetre)
                .Column(col =>
                {
                     col.Item().Text($"Reservation ID: {r.ReservationId}");
                     col.Item().Text($"Room Type: {r.RoomType}");
                     col.Item().Text($"Price: {r.Price:C}");
                     col.Item().Text($"Check-In Date: {r.CheckInDate:d}");
                     col.Item().Text($"Check-Out Date: {r.CheckOutDate:d}");
                     col.Item().Text($"Guest Count: {r.GuestCount}");
                     col.Item().Text($"Channel: {r.Channel}");
                });
    
              page.Footer()
                .AlignCenter()
                .Text(x =>
                {
                     x.Span("Thank you for your reservation!");
                });
       });
   }).GeneratePdf();
}

byte[] GenerateHtml(SyntheticReservation r)
{
    var html = $@"
    <!DOCTYPE html>
    <html lang=""en"">
    <head>
        <meta charset=""UTF-8"">
        <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
        <title>Reservation Confirmation</title>
        <style>
            body {{ font-family: Arial, sans-serif; margin: 20px; }}
            h1 {{ color: #2E86C1; }}
            .reservation-details {{ margin-top: 20px; }}
            .reservation-details p {{ margin: 5px 0; }}
        </style>
    </head>
    <body>
        <h1>Reservation Confirmation for {r.CustomerName}</h1>
        <div class=""reservation-details"">
            <p><strong>Reservation ID:</strong> {r.ReservationId}</p>
            <p><strong>Room Type:</strong> {r.RoomType}</p>
            <p><strong>Price:</strong> {r.Price:C}</p>
            <p><strong>Check-In Date:</strong> {r.CheckInDate:d}</p>
            <p><strong>Check-Out Date:</strong> {r.CheckOutDate:d}</p>
            <p><strong>Guest Count:</strong> {r.GuestCount}</p>
            <p><strong>Channel:</strong> {r.Channel}</p>
        </div>
    </body>
    </html>";
    return System.Text.Encoding.UTF8.GetBytes(html);
}

byte[] GenerateXml(SyntheticReservation r)
{
    System.Xml.Linq.XNamespace ota = "http://www.opentravel.org/OTA/2003/05";
    var xml = new System.Xml.Linq.XDocument(
        new System.Xml.Linq.XElement(ota + "OTA_HotelResNotifRQ",
            new System.Xml.Linq.XElement("HotelReservations",
                new System.Xml.Linq.XElement("HotelReservation",
                    new System.Xml.Linq.XElement("UniqueID",
                        new System.Xml.Linq.XAttribute("Type", "14"),
                        new System.Xml.Linq.XAttribute("ID", r.ReservationId.ToString())
                    ),
                    new System.Xml.Linq.XElement("RoomStays",
                        new System.Xml.Linq.XElement("RoomStay",
                            new System.Xml.Linq.XElement("RoomTypes",
                                new System.Xml.Linq.XElement("RoomType",
                                    new System.Xml.Linq.XAttribute("RoomTypeCode", r.RoomType)
                                )
                            ),
                            new System.Xml.Linq.XElement("GuestCounts",
                                new System.Xml.Linq.XElement("GuestCount",
                                    new System.Xml.Linq.XAttribute("Count", r.GuestCount)
                                )
                            ),
                            new System.Xml.Linq.XElement("TimeSpan",
                                new System.Xml.Linq.XAttribute("Start", r.CheckInDate.ToString("yyyy-MM-dd")),
                                new System.Xml.Linq.XAttribute("End", r.CheckOutDate.ToString("yyyy-MM-dd"))
                            )
                        )
                    ),
                    new System.Xml.Linq.XElement("ResGlobalInfo",
                        new System.Xml.Linq.XElement("Total",
                            new System.Xml.Linq.XAttribute("AmountAfterTax", r.Price.ToString()),
                            new System.Xml.Linq.XAttribute("CurrencyCode", "USD")
                        )
                    )
                )
            )
        )
    );
    using (var ms = new MemoryStream())
    {
        xml.Save(ms);
        return ms.ToArray();
    }
}

byte[] GenerateEml(SyntheticReservation r)
{
    var message = new MimeKit.MimeMessage();
    message.From.Add(new MimeKit.MailboxAddress("Reservations", "reservations@example.com"));
    message.To.Add(new MimeKit.MailboxAddress(r.CustomerName, "customer@example.com"));
    message.Subject = "Reservation Confirmation";
    message.Body = new MimeKit.TextPart("html")
    {
        Text = $@"
        <html>
        <body>
            <h1>Reservation Confirmation for {r.CustomerName}</h1>
            <p><strong>Reservation ID:</strong> {r.ReservationId}</p>
            <p><strong>Room Type:</strong> {r.RoomType}</p>
            <p><strong>Price:</strong> {r.Price:C}</p>
            <p><strong>Check-In Date:</strong> {r.CheckInDate:d}</p>
            <p><strong>Check-Out Date:</strong> {r.CheckOutDate:d}</p>
            <p><strong>Guest Count:</strong> {r.GuestCount}</p>
            <p><strong>Channel:</strong> {r.Channel}</p>
        </body>
        </html>"
    };
    using (var ms = new MemoryStream())
    {
        message.WriteTo(ms);
        return ms.ToArray();
    }
}


db.ReservationDocuments.Add(new ReservationDocument
{
    DocumentID = Guid.NewGuid(),
    ReservationId = reservation1.ReservationId,
    Format = DocumentFormat.Pdf,
    Channel = reservation1.Channel,
    RawContent = GeneratePdf(reservation1)
});

db.ReservationDocuments.Add(new ReservationDocument
{
    DocumentID = Guid.NewGuid(),
    ReservationId = reservation1.ReservationId,
    Format = DocumentFormat.Html,
    Channel = reservation1.Channel,
    RawContent = GenerateHtml(reservation1)
});

db.ReservationDocuments.Add(new ReservationDocument
{
    DocumentID = Guid.NewGuid(),
    ReservationId = reservation1.ReservationId,
    Format = DocumentFormat.Xml,
    Channel = reservation1.Channel,
    RawContent = GenerateXml(reservation1)
});

db.ReservationDocuments.Add(new ReservationDocument
{
    DocumentID = Guid.NewGuid(),
    ReservationId = reservation1.ReservationId,
    Format = DocumentFormat.Eml,
    Channel = reservation1.Channel,
    RawContent = GenerateEml(reservation1)
});

db.SaveChanges();
record SyntheticReservation(
    Guid ReservationId,
    string CustomerName,
    string RoomType,
    decimal Price,
    DateTime CheckInDate,
    DateTime CheckOutDate,
    int GuestCount,
    string Channel
);
