using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// MCP stdio transport, protokol mesajlarını stdout üzerinden taşır.
// Loglar stdout'a karışmasın diye stderr'e yönlendiriyoruz (Proje 3'teki
// aynı gerekçe).
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithToolsFromAssembly()
    .WithStdioServerTransport();

await builder.Build().RunAsync();
