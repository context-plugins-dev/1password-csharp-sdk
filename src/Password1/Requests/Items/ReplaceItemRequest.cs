using System;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the ReplaceItem operation.
/// </summary>
public sealed record ReplaceItemRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the item.
    /// </summary>
    public required Guid ItemUuid { get; init; }

    public required FullItem Body { get; init; }
}
