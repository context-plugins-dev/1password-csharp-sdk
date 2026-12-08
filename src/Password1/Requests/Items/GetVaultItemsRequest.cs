using System.ComponentModel.DataAnnotations;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the GetVaultItems operation.
/// </summary>
public sealed record GetVaultItemsRequest
{
    /// <summary>
    /// The UUID of the Vault to fetch Items from
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }

    /// <summary>
    /// Filter the Item collection based on Item name using SCIM eq filter
    /// </summary>
    public string? Filter { get; init; }
}
