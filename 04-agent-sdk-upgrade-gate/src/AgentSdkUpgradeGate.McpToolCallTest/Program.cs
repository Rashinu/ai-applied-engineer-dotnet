using Microsoft.Agents.AI;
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

// --- TODO (sen yazacaksın) ---
// Bir session oluştur, ajana saati/tarihi sor (RunAsync), sonucu yazdır.
// (Faz 4'te bu kodu, iki farklı SDK sürümüyle karşılaştırmak için
// yeniden kullanacağız.)
AgentSession session = await agent.CreateSessionAsync();
AgentResponse response = await agent.RunAsync(
    "Merhaba, TimeAgent! Şu anki UTC tarih ve saati öğrenebilir miyim?",
    session);
Console.WriteLine($"Ajanın cevabı: {response.Text}");
