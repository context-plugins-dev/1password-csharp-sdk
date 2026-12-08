namespace Password1.Requests.Vaults;

/// <summary>
/// The inputs of the GetVaults operation.
/// </summary>
public sealed record GetVaultsRequest
{
    /// <summary>
    /// Filter the Vault collection based on Vault name using SCIM eq filter
    /// </summary>
    public string? Filter { get; init; }
}
