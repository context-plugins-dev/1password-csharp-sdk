using Password1.Core.Models;

namespace Password1.Servers;

public class Default1PasswordEventsAuditEventsApiOptions
{
    public ProductionOptions Production { get; set; } = new();
    public Environment2Options Environment2 { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(
            () => new UrlTemplate(Production.BaseUrl, path, []),
            () => new UrlTemplate(Environment2.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://events.1password.com";
    }

    public class Environment2Options
    {
        public string BaseUrl { get; set; } = "https://events.1password.com";
    }
}
