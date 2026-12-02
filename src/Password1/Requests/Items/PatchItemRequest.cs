using System;
using System.Collections.Generic;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the PatchItem operation.
/// </summary>
public sealed record PatchItemRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the item.
    /// </summary>
    public required Guid ItemUuid { get; init; }

    public required IReadOnlyList<JsonPatch> Body { get; init; }
}
