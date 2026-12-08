using System.ComponentModel.DataAnnotations;

namespace Password1.Requests.Vaults;

/// <summary>
/// The inputs of the GetVaultById1 operation.
/// </summary>
public sealed record GetVaultById1Request
{
    /// <summary>
    /// The UUID of the Vault to fetch Items from
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }
}
