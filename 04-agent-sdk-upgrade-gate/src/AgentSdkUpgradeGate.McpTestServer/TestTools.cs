using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class TestTools
{
    [McpServerTool]
    [Description("Sunucunun şu anki (UTC) tarih ve saatini döner.")]
    public static string GetCurrentTime()
    {
        // TODO (sen yazacaksın): DateTime.UtcNow'ı okunabilir bir string
        // olarak (örn. ToString("O") ya da ToString("u")) dön.
        DateTime utcNow = DateTime.UtcNow;
        return utcNow.ToString("u");
        throw new NotImplementedException();
    }
}
