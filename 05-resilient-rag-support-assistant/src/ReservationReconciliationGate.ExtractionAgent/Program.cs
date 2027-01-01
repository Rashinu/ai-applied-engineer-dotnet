using Microsoft.EntityFrameworkCore;
using ReservationReconciliationGate.Domain;
using ReservationReconciliationGate.Infrastructure;
using Microsoft.Agents.AI;
using OllamaSharp;
using System.Text.Json;
using System.Text.Json.Serialization;


Console.WriteLine("TODO: Faz 4 — çıkarım ajanı henüz yazılmadı.");

// --- TODO 0: Ollama'ya bağlan (OllamaSharp ile) ---
// reconciliationgate-ollama container'ı port 11437'de, model llama3.2:3b.
// OllamaApiClient(new Uri("http://localhost:11437"), "llama3.2:3b") gibi bir
// şey oluşturup, Microsoft.Agents.AI'nin beklediği bir chat client'a
// (IChatClient) sarman gerekebilir — Proje 4'teki DiffInterpreterAgent'ın
// Program.cs'ine bakman faydalı olur, aynı kalıp burada da geçerli.
var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11438"),
    Timeout = TimeSpan.FromMinutes(10),
};

var ollamaApiClient = new OllamaApiClient(ollamaHttpClient, "llama3.2:3b");
var agent = new ChatClientAgent(chatClient: ollamaApiClient, instructions: @"Sen bir rezervasyon belgesi analiz asistanısın. Sana verilen metinden rezervasyon bilgilerini çıkaracaksın.

SADECE geçerli JSON formatında cevap ver. Açıklama, markdown, madde işareti, başlık veya başka hiçbir metin EKLEME — cevabın ilk karakteri { olmalı, son karakteri } olmalı.

Beklenen JSON şekli tam olarak şu:
{
  ""roomType"": ""string"",
  ""price"": 0,
  ""checkInDate"": ""YYYY-MM-DD"",
  ""checkOutDate"": ""YYYY-MM-DD"",
  ""guestCount"": 0,
  ""customerName"": ""string"",
  ""reservationDate"": ""YYYY-MM-DD"",
  ""paymentStatus"": ""string"",
  ""specialRequests"": ""string"",
  ""reservationStatus"": ""string"",
  ""persons"": [""string""],
  ""evidence"": { ""roomType"": ""metinden alıntı"", ""price"": ""metinden alıntı"" }
}

Metinde bulamadığın bir alan için boş string ("""") veya 0 kullan, asla uydurma. evidence içinde her alan için, o değeri hangi cümleden/ifadeden çıkardığını birebir alıntıla.");
// --- TODO 1: Postgres'e bağlan (Faz 2/3'teki aynı kalıp) ---
// Host=localhost;Port=5436;Database=reconciliationgatedb;Username=postgres;Password=postgres
var db = new ReservationReconciliationGateDbContext(new DbContextOptionsBuilder<ReservationReconciliationGateDbContext>()
    .UseNpgsql("Host=localhost;Port=5436;Database=reconciliationgatedb;Username=postgres;Password=postgres")
    .Options);
// --- TODO 2: İşlenecek ReservationDocument'ları oku ---
// Zaten işlenmiş (ExtractedReservationData'da karşılığı olan) dokümanları atla.
var alreadyExtractedIds = db.ExtractedReservationData.Select(e => e.DocumentID).ToHashSet();
var documents = db.ReservationDocuments.ToList();
var culture = new System.Globalization.CultureInfo("tr-TR");

foreach (var document in documents)
{
    if (alreadyExtractedIds.Contains(document.DocumentID))
    {
        Console.WriteLine($"DocumentID: {document.DocumentID} zaten işlenmiş, atlanıyor.");
        continue;
    }

    Console.WriteLine($"DocumentID: {document.DocumentID}, Format: {document.Format}, RawContent Length: {document.RawContent.Length}");

    // --- TODO 3: RawContent'i (byte[]) düz metne çevir ---
    byte[] bytes = document.RawContent;
    var docFormat = document.Format;
    var extractedText = docFormat switch
    {
        DocumentFormat.Pdf => UglyToad.PdfPig.PdfDocument.Open(bytes).GetPages().Select(p => p.Text).Aggregate((a, b) => a + "\n" + b),
        DocumentFormat.Html => BuildHtmlDocument(bytes).DocumentNode.InnerText,
        DocumentFormat.Xml => System.Text.Encoding.UTF8.GetString(bytes),
        DocumentFormat.Eml => MimeKit.MimeMessage.Load(new MemoryStream(bytes)).TextBody ?? MimeKit.MimeMessage.Load(new MemoryStream(bytes)).HtmlBody ?? "",
        _ => throw new NotSupportedException($"Unsupported document format: {docFormat}")
    };

    // --- TODO 4: LLM'e gönderip yapılandırılmış veri + kaynak alıntısı iste ---
    AgentSession agentSession = await agent.CreateSessionAsync();
    var prompt = $"Extract structured reservation data from the following text and provide source quotes for each field:\n\n{extractedText}";
    var response = await agent.RunAsync(prompt, agentSession);
    Console.WriteLine("--- MODEL CEVABI ---");
    Console.WriteLine(response.Text);
    Console.WriteLine("--- BİTTİ ---");

    // --- TODO 5: Veritabanına kaydet ---
    var jsonText = ExtractFirstJsonObject(response.Text);
    var parsed = JsonSerializer.Deserialize<ExtractionResponse>(jsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new Exception("Failed to parse extraction response.");
    var cleanedPrice = parsed.Price
        .Replace("₺", "")
        .Replace(".", "")      // binlik ayıracı sil
        .Replace(",", ".")     // ondalık virgülü noktaya çevir
        .Trim();
    var price = string.IsNullOrWhiteSpace(cleanedPrice) ? 0 : decimal.Parse(cleanedPrice, System.Globalization.CultureInfo.InvariantCulture);
    var checkIn = string.IsNullOrWhiteSpace(parsed.CheckInDate)
        ? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc)
        : DateTime.SpecifyKind(DateTime.Parse(parsed.CheckInDate, culture), DateTimeKind.Utc);
    var checkOut = string.IsNullOrWhiteSpace(parsed.CheckOutDate)
        ? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc)
        : DateTime.SpecifyKind(DateTime.Parse(parsed.CheckOutDate, culture), DateTimeKind.Utc);
    var reservationDate = string.IsNullOrWhiteSpace(parsed.ReservationDate)
        ? DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Utc)
        : DateTime.SpecifyKind(DateTime.Parse(parsed.ReservationDate, culture), DateTimeKind.Utc);
    var guestCount = string.IsNullOrWhiteSpace(parsed.GuestCount) ? 0 : int.Parse(parsed.GuestCount, culture);

    db.ExtractedReservationData.Add(new ExtractedReservationData
    {
        DocumentID = document.DocumentID,
        RoomType = parsed.RoomType,
        Price = price,
        CheckInDate = checkIn,
        CheckOutDate = checkOut,
        GuestCount = guestCount,
        CustomerName = parsed.CustomerName,
        ReservationDate = reservationDate,
        PaymentStatus = parsed.PaymentStatus,
        SpecialRequests = parsed.SpecialRequests,
        ReservationStatus = parsed.ReservationStatus
    });

    foreach (var (fieldName, sourceQuote) in parsed.Evidence)
    {
        db.ExtractionEvidence.Add(new ExtractionEvidence
        {
            EvidenceId = Guid.NewGuid(),
            DocumentID = document.DocumentID,
            FieldName = fieldName,
            SourceQuote = sourceQuote
        });
    }

    db.SaveChanges();
}

static HtmlAgilityPack.HtmlDocument BuildHtmlDocument(byte[] bytes)
{
    var htmlDoc = new HtmlAgilityPack.HtmlDocument();
    htmlDoc.LoadHtml(System.Text.Encoding.UTF8.GetString(bytes));
    return htmlDoc;
}

// Model bazen JSON'u tek ```kod bloğu``` içinde, bazen birden fazla bloğa
// bölünmüş ve aralarına/sonrasına serbest metin (Türkçe açıklama vb.) katılmış
// olarak döndürüyor. Fence sayısına güvenmek yerine, metindeki ilk '{' karakterinden
// başlayıp süslü parantez derinliğini (string literal içindekileri saymadan) takip
// ederek JSON nesnesinin gerçek sınırlarını buluyoruz.
static string ExtractFirstJsonObject(string text)
{
    var start = text.IndexOf('{');
    if (start == -1)
    {
        throw new Exception("Model cevabında JSON nesnesi bulunamadı.");
    }

    var depth = 0;
    var insideString = false;
    var escaped = false;

    for (var i = start; i < text.Length; i++)
    {
        var c = text[i];

        if (insideString)
        {
            if (escaped)
            {
                escaped = false;
            }
            else if (c == '\\')
            {
                escaped = true;
            }
            else if (c == '"')
            {
                insideString = false;
            }
            continue;
        }

        if (c == '"')
        {
            insideString = true;
        }
        else if (c == '{')
        {
            depth++;
        }
        else if (c == '}')
        {
            depth--;
            if (depth == 0)
            {
                return text[start..(i + 1)];
            }
        }
    }

    throw new Exception("Model cevabındaki JSON nesnesi kapanmamış (eşleşen '}' bulunamadı).");
}

public class ExtractionResponse
{
    public string RoomType { get; set; } = "";
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string Price { get; set; } = "";
    public string CheckInDate { get; set; } = "";
    public string CheckOutDate { get; set; } = "";
    [JsonConverter(typeof(FlexibleStringConverter))]
    public string GuestCount { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string ReservationDate { get; set; } = "";
    public string PaymentStatus { get; set; } = "";
    public string SpecialRequests { get; set; } = "";
    public string ReservationStatus { get; set; } = "";
    public string[] Persons { get; set; } = Array.Empty<string>();
    public Dictionary<string, string> Evidence { get; set; } = new();

}

// Model bazen bu alanları JSON string ("2"), bazen JSON sayı (2) olarak
// döndürüyor (aynı prompt, aynı veri, farklı çalıştırmalarda bile) —
// ikisini de kabul edip her zaman string'e çeviren esnek bir dönüştürücü.
public class FlexibleStringConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            return reader.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture);
        }
        return reader.GetString() ?? "";
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}