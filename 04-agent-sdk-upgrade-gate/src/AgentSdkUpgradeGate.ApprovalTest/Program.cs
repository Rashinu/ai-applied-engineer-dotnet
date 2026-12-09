using System.Diagnostics;
using AgentSdkUpgradeGate.Domain;
using AgentSdkUpgradeGate.Infrastructure;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OllamaSharp;

// --- MCP sunucusuna bağlan (McpTestServer, aynı get_current_time tool'u) ---
var mcpTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "approval-test",
    Command = "dotnet",
    Arguments = ["run", "--project", "../AgentSdkUpgradeGate.McpTestServer/AgentSdkUpgradeGate.McpTestServer.csproj"],
});

await using var mcpClient = await McpClient.CreateAsync(mcpTransport);
var tools = await mcpClient.ListToolsAsync();

// --- LLM istemcisi ---
var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11437"),
    Timeout = TimeSpan.FromMinutes(5),
};
IChatClient chatClient = new OllamaApiClient(ollamaHttpClient, "llama3.2:3b");

// --- ADIM 1: tool'u "onay gerektirir" olarak sarmala ---
// ApprovalRequiredAIFunction, var olan bir AIFunction'ı (McpClientTool da
// bir AIFunction'dı, Faz 3'te öğrenmiştik) alıp, "bu çağrılmadan önce
// mutlaka onay istenmeli" diye işaretleyen bir dekoratör.
var approvalRequiredTools = tools
    .Select(t => new ApprovalRequiredAIFunction(t))
    .ToList();

AIAgent agent = new ChatClientAgent(
    chatClient,
    instructions: "Sana get_current_time adında bir tool verildi. Kullanıcı saat/tarih sorduğunda bu tool'u çağır.",
    name: "ApprovalTimeAgent",
    description: "Onay gerektiren bir tool-call senaryosunu test eden ajan.",
    tools: [.. approvalRequiredTools]);

AgentSession session = await agent.CreateSessionAsync();

const string question = "Şu an saat kaç?";
string sdkVersion = typeof(AIAgent).Assembly.GetName().Version?.ToString() ?? "bilinmiyor";
var stopwatch = Stopwatch.StartNew();
bool succeeded = false;
string responseText = "";

try
{
    // --- ADIM 2: ilk soruyu sor ---
    // Beklenti: ajan get_current_time'ı çağırmak İSTİYOR ama ApprovalRequired
    // olduğu için gerçekten ÇALIŞTIRAMIYOR — bunun yerine cevapta bir
    // ToolApprovalRequestContent dönmesi gerekiyor ("onayın var mı?").
    AgentResponse firstResponse = await agent.RunAsync(question, session);

    Console.WriteLine("--- İlk cevap (onay istenmesi bekleniyor) ---");
    Console.WriteLine(firstResponse.Text);

    // response.Messages, her biri Contents listesi taşıyan ChatMessage'lardan
    // oluşuyor. Bu listenin içinde ToolApprovalRequestContent tipinde bir
    // içerik arıyoruz — OfType<T>() ile, tıpkı LINQ'de filtreleme yaparken
    // kullandığımız gibi.
    var approvalRequest = firstResponse.Messages
        .SelectMany(m => m.Contents)
        .OfType<ToolApprovalRequestContent>()
        .FirstOrDefault();

    if (approvalRequest is null)
    {
        responseText = "UYARI: Beklenen onay isteği gelmedi — model tool'u hiç çağırmaya çalışmamış olabilir.";
        Console.WriteLine(responseText);
    }
    else
    {
        // ToolCallContent'in temel tipinde "Name" yok — gerçek tool adı, onun
        // bir alt sınıfı olan FunctionCallContent'te. "as" ile güvenli bir
        // dönüşüm deniyoruz (olmazsa null döner, callId'ye düşüyoruz).
        var toolName = (approvalRequest.ToolCall as FunctionCallContent)?.Name ?? approvalRequest.ToolCall.CallId;
        Console.WriteLine($"Onay isteniyor: tool={toolName}, requestId={approvalRequest.RequestId}");

        // --- ADIM 3: onayla ---
        // CreateResponse, isteğin kendisinden (aynı RequestId ile) bir cevap
        // nesnesi üretiyor — "approved: true" diyerek onaylıyoruz.
        ToolApprovalResponseContent approvalResponse = approvalRequest.CreateResponse(
            approved: true,
            reason: "Test amaçlı otomatik onay.");

        // --- ADIM 4: onay cevabını YENİ bir mesaj olarak gönder ---
        // Burada önemli olan: session aynı session, yani ajan önceki
        // konuşmayı (ilk soruyu, kendi tool-call isteğini) hatırlıyor; biz
        // sadece "işte onayın" diyen YENİ bir mesaj ekliyoruz.
        var approvalMessage = new ChatMessage(ChatRole.User, [approvalResponse]);
        AgentResponse secondResponse = await agent.RunAsync(approvalMessage, session);

        Console.WriteLine("--- İkinci cevap (gerçek tool çağrısı sonrası) ---");
        Console.WriteLine(secondResponse.Text);

        responseText = secondResponse.Text;
        succeeded = true;
    }
}
catch (Exception ex)
{
    responseText = ex.Message;
    succeeded = false;
}
stopwatch.Stop();

// --- Sonucu Postgres'e kaydet (BehavioralTrace) ---
var dbOptions = new DbContextOptionsBuilder<AgentSdkUpgradeGateDbContext>()
    .UseNpgsql("Host=localhost;Port=5435;Database=agentsdkgatedb;Username=postgres;Password=postgres")
    .Options;
using var db = new AgentSdkUpgradeGateDbContext(dbOptions);
db.BehavioralTraces.Add(new BehavioralTrace
{
    TraceId = Guid.NewGuid(),
    SdkVersion = sdkVersion,
    ScenarioName = "ApprovalBinding",
    RequestPayload = question,
    ResponsePayload = responseText,
    LatencyMs = stopwatch.Elapsed.TotalMilliseconds,
    Succeeded = succeeded,
    CapturedAt = DateTime.UtcNow,
});
await db.SaveChangesAsync();
Console.WriteLine($"[Microsoft.Agents.AI {sdkVersion}] Sonuç BehavioralTraces tablosuna kaydedildi.");
