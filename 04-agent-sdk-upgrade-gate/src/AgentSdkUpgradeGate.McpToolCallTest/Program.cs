using System.Diagnostics;
using AgentSdkUpgradeGate.Domain;
using AgentSdkUpgradeGate.Infrastructure;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OllamaSharp;

// --- MCP sunucusuna bağlan (az önce yazdığımız McpTestServer) ---
var mcpTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "mcp-tool-call-test",
    Command = "dotnet",
    Arguments = ["run", "--project", "../AgentSdkUpgradeGate.McpTestServer/AgentSdkUpgradeGate.McpTestServer.csproj"],
});

await using var mcpClient = await McpClient.CreateAsync(mcpTransport);
var tools = await mcpClient.ListToolsAsync();

// --- LLM istemcisi (bu projenin Ollama container'ı, port 11437) ---
var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11437"),
    Timeout = TimeSpan.FromMinutes(5),
};
IChatClient chatClient = new OllamaApiClient(ollamaHttpClient, "llama3.2:3b");

// --- Ajanı kur (tanıdık kalıp) ---
AIAgent agent = new ChatClientAgent(
    chatClient,
    instructions: "Sana get_current_time adında bir tool verildi. Kullanıcı saat/tarih sorduğunda bu tool'u çağır.",
    name: "TimeAgent",
    description: "MCP tool-call senaryosunu test eden basit bir ajan.",
    tools: [.. tools]);

const string question = "Merhaba, TimeAgent! Şu anki UTC tarih ve saati öğrenebilir miyim?";
AgentSession session = await agent.CreateSessionAsync();

// --- FAZ 4: hangi SDK sürümüne karşı çalıştığımızı HARDCODE ETMEDEN,
// çalışma zamanında reflection'la öğreniyoruz. Bu dosya hem bu projede
// (1.28.0) hem McpToolCallTest.V126'da (1.26.0) derleniyor — aynı kod,
// hangi versiyonla build edildiyse onu okuyor.
string sdkVersion = typeof(AIAgent).Assembly.GetName().Version?.ToString() ?? "bilinmiyor";

var stopwatch = Stopwatch.StartNew();
bool succeeded;
string responseText;
try
{
    AgentResponse response = await agent.RunAsync(question, session);
    responseText = response.Text;
    succeeded = true;
}
catch (Exception ex)
{
    responseText = ex.Message;
    succeeded = false;
}
stopwatch.Stop();

Console.WriteLine($"[Microsoft.Agents.AI {sdkVersion}] Ajanın cevabı: {responseText}");

// --- Sonucu Postgres'e kaydet (BehavioralTrace) — gerçek bir "harness"
// olmanın şartı bu: sonuçlar bir yerde biriksin, sonra karşılaştırılabilsin.
var dbOptions = new DbContextOptionsBuilder<AgentSdkUpgradeGateDbContext>()
    .UseNpgsql("Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres")
    .Options;
using var db = new AgentSdkUpgradeGateDbContext(dbOptions);
db.BehavioralTraces.Add(new BehavioralTrace
{
    TraceId = Guid.NewGuid(),
    SdkVersion = sdkVersion,
    ScenarioName = "McpToolCall",
    RequestPayload = question,
    ResponsePayload = responseText,
    LatencyMs = stopwatch.Elapsed.TotalMilliseconds,
    Succeeded = succeeded,
    CapturedAt = DateTime.UtcNow,
});
await db.SaveChangesAsync();
Console.WriteLine("Sonuç BehavioralTraces tablosuna kaydedildi.");
