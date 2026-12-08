using Password1.Core.Models;
using Password1.Servers;

namespace Password1;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate Default1PasswordConnectActivityApi(string path) =>
        _options.Default1PasswordConnectActivityApi.Resolve(_environment, path);
    internal UrlTemplate DefaultSaaSManagerApplicationsApi(string path) =>
        _options.DefaultSaaSManagerApplicationsApi.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate Default1PasswordEventsAuditEventsApi(string path) =>
        _options.Default1PasswordEventsAuditEventsApi.Resolve(_environment, path);
    internal UrlTemplate Secondary1PasswordConnectHealthApi(string path) =>
        _options.Secondary1PasswordConnectHealthApi.Resolve(_environment, path);
}
