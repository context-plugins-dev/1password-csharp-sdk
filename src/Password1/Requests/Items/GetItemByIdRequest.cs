using System;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the GetItemById operation.
/// </summary>
public sealed record GetItemByIdRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the item.
    /// </summary>
    public required Guid ItemUuid { get; init; }
}
