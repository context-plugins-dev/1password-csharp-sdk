using System;

namespace Password1.Requests.Files;

/// <summary>
/// The inputs of the DownloadFileById operation.
/// </summary>
public sealed record DownloadFileByIdRequest
{
    /// <summary>
    /// The UUID of the Vault the item is in
    /// </summary>
    public required Guid VaultUuid { get; init; }

    /// <summary>
    /// The UUID of the Item the File is in
    /// </summary>
    public required Guid ItemUuid { get; init; }

    /// <summary>
    /// UUID of the file to get content from
    /// </summary>
    public required string FileUuid { get; init; }
}
