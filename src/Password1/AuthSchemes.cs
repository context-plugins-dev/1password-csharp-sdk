using Password1.Core;
using Password1.Core.Authentication;
using Password1.Core.Authentication.Basic;
using Password1.Core.Authentication.Bearer;
using Password1.Core.Authentication.OAuth2;
using Password1.Core.Authentication.OAuth2.AuthorizationCode;
using Password1.Core.Authentication.OAuth2.ClientCredentials;

namespace Password1;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }
    public IAuthScheme ConnectToken { get; }
    public IAuthScheme BearerAuth1PasswordConnectActivityApi { get; }
    public IAuthScheme Oauth2AuthorizationCode { get; }
    public IAuthScheme Oauth2ClientCredentials { get; }
    public IAuthScheme ClientBasicAuth { get; }

    public AuthSchemes(Password1ClientOptions options, Server server, RawClient rawClient, UriFactory urlFactory)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("PASSWORD1_BEARER_AUTH"));
        ConnectToken =
            BearerAuthScheme.Create(
                "ConnectToken",
                options.ConnectTokenProvider,
                options.ConnectToken ?? EnvironmentVariables.Get("PASSWORD1_CONNECT_TOKEN"));
        BearerAuth1PasswordConnectActivityApi =
            BearerAuthScheme.Create(
                "BearerAuth1PasswordConnectActivityApi",
                options.BearerAuth1PasswordConnectActivityApiProvider,
                options.BearerAuth1PasswordConnectActivityApi ??
                    EnvironmentVariables.Get("PASSWORD1_BEARER_AUTH1_PASSWORD_CONNECT_ACTIVITY_API"));
        Oauth2AuthorizationCode =
            OAuth2RefreshableScheme<OAuth2AuthorizationCodeCredentials>.Create(
                "Oauth2AuthorizationCode",
                options.Oauth2AuthorizationCode,
                OAuth2AuthorizationCodeStrategy.ForBasicAuthRequest(
                    server.DefaultSaaSManagerApplicationsApi("/connect/authorize"),
                    server.DefaultSaaSManagerApplicationsApi("/connect/token"),
                    rawClient,
                    urlFactory),
                options.TimeProvider,
                scope: "Apps.Read Apps.Users.Read Apps.Write Assets.Read Assets.Write AuditLog.Read Contracts.Read Contracts.Write People.Read People.Write Users.Read Users.Write Workflows.Read Workflows.Runs.Read Workflows.Runs.Execute Workflows.Runs.ReadSecrets offline_access");
        Oauth2ClientCredentials =
            OAuth2Scheme<OAuth2ClientCredentials>.Create(
                "Oauth2ClientCredentials",
                options.Oauth2ClientCredentials.WithEnvironmentDefaults(
                    "PASSWORD1_OAUTH2_CLIENT_CREDENTIALS_CLIENT_ID",
                    "PASSWORD1_OAUTH2_CLIENT_CREDENTIALS_CLIENT_SECRET",
                    "PASSWORD1_OAUTH2_CLIENT_CREDENTIALS_SCOPE"),
                OAuth2ClientCredentialsStrategy.ForBasicAuthRequest(
                    server.DefaultSaaSManagerApplicationsApi("/connect/token"),
                    rawClient),
                options.TimeProvider);
        ClientBasicAuth =
            BasicAuthScheme.Create(
                "ClientBasicAuth",
                options.ClientBasicAuthProvider,
                options.ClientBasicAuth.WithEnvironmentDefaults(
                    "PASSWORD1_CLIENT_BASIC_AUTH_USERNAME",
                    "PASSWORD1_CLIENT_BASIC_AUTH_PASSWORD"));
    }
}
