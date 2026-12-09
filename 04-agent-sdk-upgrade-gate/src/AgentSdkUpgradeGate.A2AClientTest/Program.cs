using A2A;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.A2A;
using Microsoft.Extensions.Logging;

// --- A2A sunucusuna (AgentSdkUpgradeGate.A2AHost, ayrı bir process olarak
// çalışıyor olmalı — "dotnet run" ile başlat) bağlan ---
var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5265") };
IA2AClient a2aClient = new A2AClient(new Uri("http://localhost:5265/a2a"), httpClient);

using var loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

// --- Uzaktaki ajanı, YEREL bir AIAgent gibi kullan ---
// Burada "sihir" olan şey şu: artık elimizde Proje 3'teki ile BİREBİR AYNI
// AIAgent tipi var — ama bu sefer onun arkasında yerel bir obje değil,
// HTTP üzerinden A2A protokolüyle konuşan uzak bir ajan var.
AIAgent remoteAgent = a2aClient.AsAIAgent(
    new A2AAgentOptions { Name = "RemoteEchoAgent" },
    loggerFactory);

// --- TODO (sen yazacaksın) ---
// Bir session oluştur (remoteAgent.CreateSessionAsync()), ajana bir mesaj
// gönder (remoteAgent.RunAsync(mesaj, session)), sonucu ekrana yazdır.
// (Host'un (A2AHost) önceden, ayrı bir terminalde "dotnet run" ile
// çalışıyor olması gerekiyor.)
AgentSession session = await remoteAgent.CreateSessionAsync();

AgentResponse response = await remoteAgent.RunAsync(
    "Merhaba, EchoAgent! Beni duyuyor musun?",
    session);

Console.WriteLine($"Ajanın cevabı: {response.Text}");
