using Password1.Models;

namespace Password1.Requests.Devices;

/// <summary>
/// The inputs of the PutApiAssetsV1ById operation.
/// </summary>
public sealed record PutApiAssetsV1ByIdRequest
{
    /// <summary>
    /// Optional SaaS Manager device ID to replace. If omitted a new device is created.
    /// </summary>
    public required string Id { get; init; }

    public required Device Body { get; init; }
}
