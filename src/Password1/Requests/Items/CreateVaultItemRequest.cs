using System.ComponentModel.DataAnnotations;
using Password1.Models;

namespace Password1.Requests.Items;

/// <summary>
/// The inputs of the CreateVaultItem operation.
/// </summary>
public sealed record CreateVaultItemRequest
{
    /// <summary>
    /// The UUID of the Vault to create an Item in
    /// </summary>
    [RegularExpression("^[\\da-z]{26}$")]
    public required string VaultUuid { get; init; }

    public FullItem? Body { get; init; }
}
