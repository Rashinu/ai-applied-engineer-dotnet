namespace AgentSdkUpgradeGate.Domain;

public class SdkVersionContract
{
    public Guid ContractId { get; set; }
    public string SdkName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string ScenarioName { get; set; } = string.Empty;
    public string ExpectedFingerprint { get; set; } = string.Empty;
    public DateTime CapturedAt { get; set; }
}
