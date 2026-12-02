using System;

namespace Password1.Requests.Vaults;

/// <summary>
/// The inputs of the GetVaultById operation.
/// </summary>
public sealed record GetVaultByIdRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }
}
