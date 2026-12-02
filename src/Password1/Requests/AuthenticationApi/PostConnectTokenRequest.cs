using Password1.Models.Enums;

namespace Password1.Requests.AuthenticationApi;

/// <summary>
/// The inputs of the PostConnectToken operation.
/// </summary>
public sealed record PostConnectTokenRequest
{
    /// <summary>
    /// The OAuth 2.0 grant type.
    /// </summary>
    public required GrantType GrantType { get; init; }

    /// <summary>
    /// Space-separated scopes to request. Defaults to all scopes configured for the app.
    /// </summary>
    public string? Scope { get; init; }

    /// <summary>
    /// The authorization code (Authorization Code flow).
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// Must match the redirect URI from the authorization request (Authorization Code flow).
    /// </summary>
    public string? RedirectUri { get; init; }

    /// <summary>
    /// The refresh token (Refresh flow).
    /// </summary>
    public string? RefreshToken { get; init; }
}
