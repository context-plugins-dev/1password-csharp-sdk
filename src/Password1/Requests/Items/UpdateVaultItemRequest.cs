using System.ComponentModel.DataAnnotations;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the UpdateVaultItem operation.
/// </summary>
public sealed record UpdateVaultItemRequest
{
    /// <summary>
    /// The UUID of the Item's Vault
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item to update
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string ItemUuid { get; init; }

    public FullItem? Body { get; init; }
}
