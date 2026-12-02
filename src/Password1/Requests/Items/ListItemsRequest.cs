using System;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the ListItems operation.
/// </summary>
public sealed record ListItemsRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// A SCIM-style filter to narrow results. For example, use title eq "Example" to filter items by title.
    /// </summary>
    public string? Filter { get; init; }
}
