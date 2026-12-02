using System;

namespace Password1.Requests.Files;

/// <summary>
/// The inputs of the GetFileById operation.
/// </summary>
public sealed record GetFileByIdRequest
{
    /// <summary>
    /// The UUID of the vault.
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the item.
    /// </summary>
    public required Guid ItemUuid { get; init; }

    /// <summary>
    /// The UUID of the file.
    /// </summary>
    public required Guid FileUuid { get; init; }

    /// <summary>
    /// When set to true, file content is included inline in the response.
    /// </summary>
    public bool InlineFiles { get; init; } = false;
}
