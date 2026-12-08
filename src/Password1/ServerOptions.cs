using Password1.Servers;

namespace Password1;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public Default1PasswordConnectActivityApiOptions Default1PasswordConnectActivityApi { get; set; } = new();
    public DefaultSaaSManagerApplicationsApiOptions DefaultSaaSManagerApplicationsApi { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public Default1PasswordEventsAuditEventsApiOptions Default1PasswordEventsAuditEventsApi { get; set; } = new();
    public Secondary1PasswordConnectHealthApiOptions Secondary1PasswordConnectHealthApi { get; set; } = new();
}
