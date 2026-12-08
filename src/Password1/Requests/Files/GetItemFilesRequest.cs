using System;

namespace Password1.Requests.Files;

/// <summary>
/// The inputs of the GetItemFiles operation.
/// </summary>
public sealed record GetItemFilesRequest
{
    /// <summary>
    /// The UUID of the Vault to fetch Items from
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item to fetch files from
    /// </summary>
    public required Guid ItemUuid { get; init; }

    /// <summary>
    /// Tells server to return the base64-encoded file contents in the response.
    /// </summary>
    public bool? InlineFiles { get; init; }
}
