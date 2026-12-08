using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the PatchVaultItem operation.
/// </summary>
public sealed record PatchVaultItemRequest
{
    /// <summary>
    /// The UUID of the Vault the item is in
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item to update
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string ItemUuid { get; init; }

    public IReadOnlyList<Patch>? Body { get; init; }
}
