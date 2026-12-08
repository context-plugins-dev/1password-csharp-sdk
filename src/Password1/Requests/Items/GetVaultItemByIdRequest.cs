using System.ComponentModel.DataAnnotations;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the GetVaultItemById operation.
/// </summary>
public sealed record GetVaultItemByIdRequest
{
    /// <summary>
    /// The UUID of the Vault to fetch Item from
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item to fetch
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string ItemUuid { get; init; }
}
