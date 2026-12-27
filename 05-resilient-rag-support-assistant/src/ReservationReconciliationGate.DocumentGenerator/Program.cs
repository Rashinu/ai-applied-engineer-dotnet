using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using ReservationReconciliationGate.Domain;
using ReservationReconciliationGate.Infrastructure;

Console.WriteLine("TODO: Faz 3 — doküman üretimi henüz yazılmadı.");

// --- TODO 0: QuestPDF Community lisansını ayarla (zorunlu, yoksa çalışma zamanında hata verir) ---
// QuestPDF.Settings.License = LicenseType.Community;

// --- TODO 1: Postgres'e bağlan (Faz 2'deki aynı kalıp) ---
// Host=localhost;Port=5436;Database=reconciliationgatedb;Username=postgres;Password=postgres

// --- TODO 2: N tane sentetik rezervasyon için temel veri üret ---
// Her rezervasyon için: ReservationId (Guid.NewGuid()), CustomerName, RoomType,
// Price, CheckInDate/CheckOutDate, GuestCount, Channel (ör. "Booking.com",
// "Doğrudan") gibi "gerçek" (doküman üretiminde kullanılacak temel) değerler.
// Bunları bir liste/record olarak tut — her format bu AYNI veriden üretilecek,
// böylece dört format da aynı rezervasyonu anlatıyor olacak.

// --- TODO 3: Her format için bir üretim fonksiyonu yaz ---
// GeneratePdf(...)  -> QuestPDF ile bir "kontrat" sayfası oluştur, byte[] döndür
//   (QuestPDF: Document.Create(container => { ... }).GeneratePdf() gibi bir API'si var,
//   resmi dokümantasyonuna/örneklerine bakman gerekebilir)
// GenerateHtml(...) -> düz bir string/StringBuilder ile basit bir HTML onay sayfası
//   oluştur (kanal rezervasyon özeti gibi), UTF8 byte[]'e çevir
// GenerateXml(...)  -> System.Xml.Linq (XElement/XDocument) ile OTA_HotelResNotifRQ
//   yapısına benzer bir XML oluştur (Faz 1'deki Madde 0 notlarına bak:
//   2003/05 OTA namespace, ResStatus: Commit/Modify/Cancel)
// GenerateEml(...)  -> MimeKit ile bir MimeMessage oluştur (From/To/Subject/Body),
//   .WriteTo(stream) ile byte[]'e yaz — "sonradan gelen değişiklik e-postası"
//   senaryosu için bazı rezervasyonlara ikinci bir EML (farklı/çelişkili bir
//   değerle) de üretebilirsin

// --- TODO 4: Her rezervasyon için ReservationDocument nesneleri oluştur ---
// Format, Channel, RawContent alanlarını doldur, DocumentID = Guid.NewGuid()
// DbContext üzerinden kaydet (dbContext.ReservationDocuments.Add(...))

// --- TODO 5: dotnet run ile çalıştır, Postgres'te doğrula ---
// SELECT "DocumentID", "ReservationId", "Format", "Channel" FROM "ReservationDocuments";

// Not: PmsReservationRecord üretimi bu fazda YOK — "sistemde ne yazıyor" verisi,
// Faz 6'daki bozulma-enjeksiyonunun bir parçası olacak (bazı kayıtlar dokümanla
// birebir eşleşecek "temiz" kayıtlar, bazıları kasıtlı farklı/bozuk kayıtlar).
