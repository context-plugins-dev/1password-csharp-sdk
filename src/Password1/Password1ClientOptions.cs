using System;
using System.Collections.Generic;
using Password1.Core.Authentication;
using Password1.Core.Authentication.Basic;
using Password1.Core.Authentication.OAuth2.AuthorizationCode;
using Password1.Core.Authentication.OAuth2.ClientCredentials;
using Password1.Core.Configuration;
using Password1.Core.Hooks;
using Password1.Servers;

namespace Password1;

public class Password1ClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// A partnership API bearer token provided by 1Password. Each request must include this token in the Authorization header.
    /// </summary>
    public string? BearerAuth { get; set; }
    public CredentialProvider<string>? BearerAuthProvider { get; set; }
    /// <summary>
    /// A bearer access token obtained via OAuth 2.0.
    /// </summary>
    public string? ConnectToken { get; set; }
    public CredentialProvider<string>? ConnectTokenProvider { get; set; }
    /// <summary>
    /// A Connect server access token generated from 1Password. Each request must include this token in the Authorization header.
    /// </summary>
    public string? BearerAuth1PasswordConnectActivityApi { get; set; }
    public CredentialProvider<string>? BearerAuth1PasswordConnectActivityApiProvider { get; set; }
    /// <summary>
    /// OAuth 2.0. Obtain an access token via the Client Credentials or Authorization Code flow, then send it as <c>Authorization: Bearer &lt;token&gt;</c>.
    /// </summary>
    public OAuth2AuthorizationCodeCredentials? Oauth2AuthorizationCode { get; set; }
    /// <summary>
    /// OAuth 2.0. Obtain an access token via the Client Credentials or Authorization Code flow, then send it as <c>Authorization: Bearer &lt;token&gt;</c>.
    /// </summary>
    public OAuth2ClientCredentials? Oauth2ClientCredentials { get; set; }
    /// <summary>
    /// HTTP Basic authentication: the client ID and client secret, joined with a colon and Base64-encoded (RFC 7617).
    /// </summary>
    public BasicAuthCredentials? ClientBasicAuth { get; set; }
    public CredentialProvider<BasicAuthCredentials>? ClientBasicAuthProvider { get; set; }
}
