using System;

namespace Password1.Requests.Files;

/// <summary>
/// The inputs of the GetDetailsOfFileById operation.
/// </summary>
public sealed record GetDetailsOfFileByIdRequest
{
    /// <summary>
    /// The UUID of the Vault to fetch Item from
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item to fetch File from
    /// </summary>
    public required Guid ItemUuid { get; init; }

    /// <summary>
    /// The UUID of the File to fetch
    /// </summary>
    public required Guid FileUuid { get; init; }

    /// <summary>
    /// Tells server to return the base64-encoded file contents in the response.
    /// </summary>
    public bool? InlineFiles { get; init; }
}
