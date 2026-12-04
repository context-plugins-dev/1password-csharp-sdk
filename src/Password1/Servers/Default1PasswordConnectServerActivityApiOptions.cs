using Password1.Core.Models;

namespace Password1.Servers;

public class Default1PasswordConnectServerActivityApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "http://localhost:8080";
    }
}
