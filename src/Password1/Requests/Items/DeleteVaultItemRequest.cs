using System.ComponentModel.DataAnnotations;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the DeleteVaultItem operation.
/// </summary>
public sealed record DeleteVaultItemRequest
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
}
