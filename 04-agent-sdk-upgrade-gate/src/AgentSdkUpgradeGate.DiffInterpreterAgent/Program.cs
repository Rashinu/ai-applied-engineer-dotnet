using AgentSdkUpgradeGate.Infrastructure;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using OllamaSharp;

// --- TODO 1: Postgres'e bağlan (diğer projelerdeki gibi) ---
// Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres
var db = new AgentSdkUpgradeGateDbContext(new DbContextOptionsBuilder<AgentSdkUpgradeGateDbContext>()
    .UseNpgsql("Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres")
    .Options);

// --- TODO 2: Her ScenarioName için 1.26.0.0 ve 1.28.0.0 kayıtlarını ayrı ayrı çek ---
// - Her grup için: n, başarı oranı (%), ortalama LatencyMs
// - Bunları bir ScenarioStats listesine doldur (sınıf en altta tanımlı, alanlarına bak)
var scenarioStatsList = db.BehavioralTraces
    .Where(bt => bt.SdkVersion == "1.26.0.0" || bt.SdkVersion == "1.28.0.0")
    .GroupBy(bt => bt.ScenarioName)
    .Select(g => new ScenarioStats
    {
        ScenarioName = g.Key,
        SuccessRate126 = g.Where(bt => bt.SdkVersion == "1.26.0.0").Average(bt => bt.Succeeded ? 1.0 : 0.0) * 100,
        SuccessRate128 = g.Where(bt => bt.SdkVersion == "1.28.0.0").Average(bt => bt.Succeeded ? 1.0 : 0.0) * 100,
        AvgLatency126 = g.Where(bt => bt.SdkVersion == "1.26.0.0").Average(bt => bt.LatencyMs),
        AvgLatency128 = g.Where(bt => bt.SdkVersion == "1.28.0.0").Average(bt => bt.LatencyMs)
    })
    .ToList();
// --- TODO 3: KARAR MANTIĞI (deterministik, model karışmıyor) ---
// Her ScenarioStats için:
// - latencyDiffPercent = |latency128 - latency126| / latency126 * 100
// - Decision = "GÜVENLİ" eğer (başarı126 == 100 VE başarı128 == 100 VE latencyDiffPercent < 25)
//              aksi halde "İNCELEME GEREKİYOR"
// (Bu satırları yazarken dikkat: ondalık bölme yaparken int/int yapma, double kullan)
foreach (var stats in scenarioStatsList)
{
    stats.LatencyDiffPercent = Math.Abs(stats.AvgLatency128 - stats.AvgLatency126) / stats.AvgLatency126 * 100;
    stats.Decision = (stats.SuccessRate126 >= 99.9 && stats.SuccessRate128 >= 99.9 && stats.LatencyDiffPercent < 25)
        ? "GÜVENLİ"
        : "İNCELEME GEREKİYOR";
}

// --- TODO 4: data/known-breaking-changes.md dosyasını oku (File.ReadAllText) ---
// Yol: ../../data/known-breaking-changes.md (proje klasöründen bakıldığında)
var knownBreakingChanges = File.ReadAllText("../../data/known-breaking-changes.md");
// --- TODO 5: Ollama agent'ını kur (diğer projelerdeki tanıdık kalıp) ---
// HttpClient -> OllamaApiClient(ollamaHttpClient, "llama3.2:3b") -> ChatClientAgent
// instructions: ajana açıkça söyle — "KARARI SEN VERMEYECEKSİN, karar zaten verildi,
// sana verilen sayılarla bu kararı GEREKÇELENDİR, sayıları uydurma, sadece sana
// verilenleri kullan"
var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11437"),
    Timeout = TimeSpan.FromMinutes(10),
};
var ollamaApiClient = new OllamaApiClient(ollamaHttpClient, "llama3.2:3b");
var agent = new ChatClientAgent(
    chatClient: ollamaApiClient,
    instructions: "KARARI SEN VERMEYECEKSİN, karar zaten verildi, sana verilen sayılarla bu kararı GEREKÇELENDİR, sayıları uydurma, sadece sana verilenleri kullan");


// --- TODO 6: Her ScenarioStats için agent'a bir prompt gönder ---
// Prompt'a şunları koy: ScenarioName, her iki sürümün başarı oranı + latency'si,
// latencyDiffPercent, Decision (zaten hesaplanmış!), ve known-breaking-changes.md
// içeriğinden bu senaryoyla ilgili olabilecek kısım.
// agent.RunAsync(prompt, session) ile cevabı al, yazdır.
AgentSession session = await agent.CreateSessionAsync();
foreach (var stats in scenarioStatsList)
{
    var prompt = $@"
Sen bir yazılım kalite güvence uzmanısın. Aşağıdaki senaryonun  ";
    prompt += $"Senaryo Adı: {stats.ScenarioName}";
    prompt += $"Başarı Oranı: [{stats.SuccessRate126}, {stats.SuccessRate128}]";
    prompt += $"Latency: [{stats.AvgLatency126}, {stats.AvgLatency128}]";
    prompt += $"Latency Farkı (%): {stats.LatencyDiffPercent}";
    prompt += $"Karar: {stats.Decision}"; 
    prompt += $"Bilinen Kırılmalar: {knownBreakingChanges}";

var response = await agent.RunAsync(prompt, session);
    Console.WriteLine($"Senaryo: {stats.ScenarioName}");
    Console.WriteLine($"Agent Cevabı: {response}");
}

// --- TODO 7 (opsiyonel ama önerilir): Sonuçları BehavioralTrace'e değil,
// yeni bir yere yazmana gerek yok — bu fazda sadece konsola yazdırmak yeterli.
// İstersen ScenarioName + Decision + agent'ın açıklamasını bir .md dosyasına
// da yazabilirsin (Faz 7'de README'ye eklenecek Sonuç Tablosu'na ek bilgi olur).
var resultsFilePath = "../../data/agent-analysis-results.md";
using (var writer = new StreamWriter(resultsFilePath))
{
    writer.WriteLine("# Agent Analysis Results");
    foreach (var stats in scenarioStatsList)
    {
        writer.WriteLine($"## Senaryo: {stats.ScenarioName}");
        writer.WriteLine($"- Başarı Oranı: [{stats.SuccessRate126}, {stats.SuccessRate128}]");
        writer.WriteLine($"- Latency: [{stats.AvgLatency126}, {stats.AvgLatency128}]");
        writer.WriteLine($"- Latency Farkı (%): {stats.LatencyDiffPercent}");
        writer.WriteLine($"- Karar: {stats.Decision}");
        writer.WriteLine();
    }
}

public class ScenarioStats
{
    public required string ScenarioName { get; set; }
    public double SuccessRate126 { get; set; }
    public double SuccessRate128 { get; set; }
    public double AvgLatency126 { get; set; }
    public double AvgLatency128 { get; set; }
    public double LatencyDiffPercent { get; set; }
    public string Decision { get; set; } = "";
}
