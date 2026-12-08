namespace AgentSdkUpgradeGate.Domain;

public class BehavioralTrace
{
    public Guid TraceId { get; set; }
    public string SdkVersion { get; set; } = string.Empty;
    public string ScenarioName { get; set; } = string.Empty;
    public string RequestPayload { get; set; } = string.Empty;
    public string ResponsePayload { get; set; } = string.Empty;
    public double LatencyMs { get; set; }
    public bool Succeeded { get; set; }
    public DateTime CapturedAt { get; set; }
}
