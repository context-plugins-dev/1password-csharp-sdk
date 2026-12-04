using Password1.Core.Models;

namespace Password1.Servers;

public class DefaultSaaSManagerApplicationsApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://app.trelica.com";
    }
}
