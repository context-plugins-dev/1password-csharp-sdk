using System;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the CreateItem operation.
/// </summary>
public sealed record CreateItemRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    public required FullItem Body { get; init; }
}
