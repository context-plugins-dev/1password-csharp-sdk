namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the GetApiScimV2Users operation.
/// </summary>
public sealed record GetApiScimV2UsersRequest
{
    /// <summary>
    /// The 1-based index of the first result to return.
    /// </summary>
    public int StartIndex { get; init; } = 0;

    /// <summary>
    /// The maximum number of results per page (default and maximum 100).
    /// </summary>
    public int? Count { get; init; }

    /// <summary>
    /// An optional SCIM filter expression (<see href="https://tools.ietf.org/html/rfc7644#section-3.4.2.2">RFC 7644 §3.4.2.2</see>).
    /// Examples: <c>userName eq "john.doe@example.com"</c> (a specific user); <c>active eq true</c>
    /// (enabled users); <c>userName sw "john"</c> (user names starting with "john");
    /// <c>name.familyName eq "Smith"</c>.
    /// </summary>
    public string? Filter { get; init; }
}
