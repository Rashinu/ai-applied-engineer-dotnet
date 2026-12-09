using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

// --- LLM istemcisi (Proje 2/3'teki aynı desen) ---
// Bu proje için ayrı, kendine özel bir Ollama container'ı (port 11437).
var ollamaHttpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11437"),
    Timeout = TimeSpan.FromMinutes(5),
};
IChatClient chatClient = new OllamaApiClient(ollamaHttpClient, "llama3.2:3b");

// --- Ajanı kur (tanıdık — Proje 3'teki ChatClientAgent ile birebir aynı) ---
// TODO (sen yazacaksın): bu ajanın "instructions"ı — kimliği ve görevi ne?

const string instructions = "Sana gelen mesajları al ve aynen geri gönder. Yani, bana yazılan her şeyi tekrar et.";

AIAgent agent = new ChatClientAgent(
    chatClient,
    instructions: instructions,
    name: "EchoAgent",
    description: "A2A üzerinden test edilen basit bir ajan.");

// --- YENİ KISIM 1: ajanı A2A sunucusuna tanıt ---
// options.ServerOptions, A2AServerOptions tipinde (SupportsStreaming,
// AutoAppendHistory gibi ayarlar) — şimdilik varsayılanlarla bırakıyoruz.
builder.Services.AddA2AServer(agent, options => { });

var app = builder.Build();

// --- YENİ KISIM 2: ajanı HTTP'de gerçekten erişilebilir yap ---
app.MapA2AJsonRpc(agent, "/a2a");

app.Run();
