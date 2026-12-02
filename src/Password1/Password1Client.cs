using System.Net.Http;
using Password1.Api;
using Password1.Core;
using Password1.Core.Configuration;
using Password1.Core.Logging;
using Password1.Core.Models;

namespace Password1;

/// <summary>
/// The 1Password Partnership API enables partners to manage the provisioning and deprovisioning of third-party partner billing accounts for customers. Partners can create billing accounts, retrieve account details, update account expiration dates, and delete accounts. The API supports partner billing accounts for 1Password individual and family accounts. Team and business accounts are not supported through this API.
/// </summary>
public sealed class Password1Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public Password1Client(HttpClient httpClient, Password1ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var httpStatusPolicy = new HttpStatusPolicy([]);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "Password1Client/1.0.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var resiliencePipelineFactory = new ResiliencePipelineFactory(options.Retry, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("PASSWORD1_LOG"),
            "Password1Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                httpStatusPolicy,
                headersFactory,
                resiliencePipelineFactory,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options, _server, _rawClient, urlFactory);
    }

    /// <summary>
    /// Operations for managing partner billing accounts for customers, including creating, retrieving, updating, and deleting billing accounts.
    /// </summary>
    public Accounts Accounts => field ??= new Accounts(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for listing API requests made to the Connect server.
    /// </summary>
    public Activity Activity => field ??= new Activity(_rawClient, _server, _auth);

    /// <summary>
    /// List, search and manage applications, and list the accounts (users) on an application.
    /// </summary>
    public Applications Applications => field ??= new Applications(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve information about actions performed by team members within a 1Password account, including when an action was performed and by whom, along with details about the type and object of the action.
    /// </summary>
    public AuditEvents AuditEvents => field ??= new AuditEvents(_rawClient, _server, _auth);

    /// <summary>
    /// Read your organization's audit log: a continuous, filterable stream of events.
    /// </summary>
    public AuditLog AuditLog => field ??= new AuditLog(_rawClient, _server);

    /// <summary>
    /// Obtain an OAuth 2.0 access token. Use the Client Credentials flow for machine-to-machine access, or the Authorization Code flow to act on behalf of a user.
    /// </summary>
    public AuthenticationApi AuthenticationApi => field ??= new AuthenticationApi(_rawClient, _server, _auth);

    /// <summary>
    /// List and manage contracts.
    /// </summary>
    public Contracts Contracts => field ??= new Contracts(_rawClient, _server, _auth);

    /// <summary>
    /// List and manage devices. The endpoints live under <c>/api/assets</c>.
    /// </summary>
    public Devices Devices => field ??= new Devices(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for listing and retrieving files attached to items.
    /// </summary>
    public Files Files => field ??= new Files(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for checking the health and status of the Connect server.
    /// </summary>
    public Health Health => field ??= new Health(_rawClient, _server);

    /// <summary>
    /// Retrieve information about the authentication token being used, including its features and permissions.
    /// </summary>
    public Introspection Introspection => field ??= new Introspection(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve information about items in shared vaults that have been modified, accessed, or used, including the user who accessed the item, when it was accessed, and the vault where the item is stored.
    /// </summary>
    public ItemUsages ItemUsages => field ??= new ItemUsages(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for creating, reading, updating, and deleting items within vaults.
    /// </summary>
    public Items Items => field ??= new Items(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for retrieving Prometheus-style metrics from the Connect server.
    /// </summary>
    public Metrics Metrics => field ??= new Metrics(_rawClient, _server);

    /// <summary>
    /// List, search and manage the people in your organization.
    /// </summary>
    public People People => field ??= new People(_rawClient, _server, _auth);

    /// <summary>
    /// Provision and manage users via the SCIM 2.0 protocol (RFC 7644). These endpoints follow the SCIM standard rather than the conventions used by the rest of the SaaS Manager API: they use <c>startIndex</c>/<c>count</c> paging, return a SCIM <c>ListResponse</c> envelope, identify schemas with <c>urn:</c> URIs, and exchange <c>application/scim+json</c>. The <c>ResourceTypes</c> endpoints support SCIM discovery (RFC 7643).
    /// </summary>
    public Scim Scim => field ??= new Scim(_rawClient, _server, _auth);

    /// <summary>
    /// Retrieve information about sign-in attempts to 1Password accounts, including the name and IP address of the user who attempted to sign in, when the attempt was made, and for failed attempts the cause of failure.
    /// </summary>
    public SignInAttempts SignInAttempts => field ??= new SignInAttempts(_rawClient, _server, _auth);

    /// <summary>
    /// List and manage teams and the team hierarchy.
    /// </summary>
    public Teams Teams => field ??= new Teams(_rawClient, _server, _auth);

    /// <summary>
    /// Operations for listing and retrieving vaults available to the Connect server.
    /// </summary>
    public Vaults Vaults => field ??= new Vaults(_rawClient, _server, _auth);

    /// <summary>
    /// List workflows (with their triggers and steps), list their runs, and fire signals on steps that are waiting for input.
    /// </summary>
    public Workflows Workflows => field ??= new Workflows(_rawClient, _server, _auth);
}
