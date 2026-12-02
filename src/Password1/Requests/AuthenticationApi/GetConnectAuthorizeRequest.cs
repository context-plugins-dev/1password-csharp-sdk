namespace Password1.Requests.AuthenticationApi;

/// <summary>
/// The inputs of the GetConnectAuthorize operation.
/// </summary>
public sealed record GetConnectAuthorizeRequest
{
    /// <summary>
    /// Must be <c>code</c>.
    /// </summary>
    public required string ResponseType { get; init; }

    /// <summary>
    /// The app's client ID.
    /// </summary>
    public required string ClientId { get; init; }

    /// <summary>
    /// The URL to redirect back to; must match a redirect URI configured on the app.
    /// </summary>
    public required string RedirectUri { get; init; }

    /// <summary>
    /// Space-separated scopes to request.
    /// </summary>
    public required string Scope { get; init; }

    /// <summary>
    /// An opaque value echoed back on the redirect; use it to maintain state and prevent CSRF.
    /// </summary>
    public string? State { get; init; }

    /// <summary>
    /// Force <c>login</c> (re-authenticate) or <c>consent</c> (re-consent).
    /// </summary>
    public string? Prompt { get; init; }
}
