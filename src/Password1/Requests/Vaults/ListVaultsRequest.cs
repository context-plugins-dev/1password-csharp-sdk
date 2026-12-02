namespace Password1.Requests.Vaults;

/// <summary>
/// The inputs of the ListVaults operation.
/// </summary>
public sealed record ListVaultsRequest
{
    /// <summary>
    /// A SCIM-style filter to narrow results. For example, use title eq "Example" to filter items by title.
    /// </summary>
    public string? Filter { get; init; }
}
