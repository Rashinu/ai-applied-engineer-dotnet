using AgentSdkUpgradeGate.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;

// --- ML.NET'in beklediği giriş/çıkış POCO'ları ---
// NOT: Latency float olmalı, BehavioralTrace'teki LatencyMs double — dönüşüm gerekecek.

// --- TODO 1: ScenarioName'i belirle (önce "McpToolCall" ile dene) ---
const string scenarioName = "McpToolCall"; // sonra "ApprovalBinding" ile de çalıştır

// --- TODO 2: Postgres'ten bu senaryonun 1.26.0 ve 1.28.0 kayıtlarını çek ---
// - DbContextOptionsBuilder ile bağlan (diğer test projelerindeki gibi, Host=localhost;Port=5435;...)
// - db.BehavioralTraces.Where(...).OrderBy(...) ile önce 1.26.0'ın 11 LatencyMs'ini,
//   sonra 1.28.0'ın 11 LatencyMs'ini al (iki ayrı sorgu + Concat, ya da tek sorgu + sıralama mantığı sana kalmış)
// - Hepsini float'a çevirip List<LatencyPoint> oluştur
const string connectionString = "Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres";
DbContextOptions<AgentSdkUpgradeGateDbContext> dbOptions = new DbContextOptionsBuilder<AgentSdkUpgradeGateDbContext>()
    .UseNpgsql(connectionString)
    .Options;
List<LatencyPoint> latencyPoints;
using (var db = new AgentSdkUpgradeGateDbContext(dbOptions))
{
    latencyPoints = db.BehavioralTraces
        .Where(bt => bt.ScenarioName == scenarioName && (bt.SdkVersion == "1.26.0.0" || bt.SdkVersion == "1.28.0.0"))
        .OrderBy(bt=> bt.SdkVersion).ThenBy(bt => bt.CapturedAt)
        .Select(bt => new LatencyPoint { Latency = (float)bt.LatencyMs })
        .ToList(); 

}


// --- TODO 3: MLContext + LoadFromEnumerable ile IDataView oluştur ---
var dataView = new MLContext().Data.LoadFromEnumerable(latencyPoints);


// --- TODO 4: mlContext.Transforms.DetectChangePointBySsa(...) pipeline'ını kur ---
// confidence: 95, changeHistoryLength: 8, trainingWindowSize: 10, seasonalityWindowSize: 4
// (yukarıdaki kısıtı unutma: trainingWindowSize > 2 * seasonalityWindowSize)
var mlContext = new MLContext();
var pipeline = mlContext.Transforms.DetectChangePointBySsa(
    outputColumnName: nameof(ChangePointPrediction.Prediction),
    inputColumnName: nameof(LatencyPoint.Latency),
    confidence: 0.95,
    changeHistoryLength: 8,
    trainingWindowSize: 10,
    seasonalityWindowSize: 4);


// --- TODO 5: pipeline.Fit(dataView) -> transformedModel.Transform(dataView) ---
// -> mlContext.Data.CreateEnumerable<ChangePointPrediction>(..., reuseRowObject: false)
var pipelineModel = pipeline.Fit(dataView);
var transformedData = pipelineModel.Transform(dataView);
var predictions = mlContext.Data.CreateEnumerable<ChangePointPrediction>(transformedData, reuseRowObject: false).ToList();

// --- TODO 6: Her noktayı yazdır (index, hangi sürüme ait, latency, Alert/RawScore/PValue) ---
// Özellikle index 11'deki (1.26->1.28 sınırı) satıra dikkat çek: Alert=1 mi?
Console.WriteLine("Index\tSdkVersion\tLatency\tAlert\tRawScore\tPValue");
for (int i = 0; i < predictions.Count; i++)
{
    var sdkVersion = (i < 11) ? "1.26.0.0" : "1.28.0.0";
    var latency = latencyPoints[i].Latency;
    var alert = predictions[i].Prediction[0];
    var rawScore = predictions[i].Prediction[1];
    var pValue = predictions[i].Prediction[2];
    Console.WriteLine($"{i}\t{sdkVersion}\t{latency}\t{alert}\t{rawScore}\t{pValue}");
}   

public class LatencyPoint
{
    public float Latency { get; set; }
}

public class ChangePointPrediction
{
    [Microsoft.ML.Data.VectorType(4)]
    public double[] Prediction { get; set; } = default!;
}
