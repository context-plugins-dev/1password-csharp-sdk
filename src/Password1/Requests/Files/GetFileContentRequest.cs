using System;

namespace Password1.Requests.Files;

/// <summary>
/// The inputs of the GetFileContent operation.
/// </summary>
public sealed record GetFileContentRequest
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
}
