using Password1.Models;

namespace Password1.Requests.Devices;

/// <summary>
/// The inputs of the PatchApiAssetsV1ById operation.
/// </summary>
public sealed record PatchApiAssetsV1ByIdRequest
{
    /// <summary>
    /// The device's SaaS Manager ID.
    /// </summary>
    public required string Id { get; init; }

    public required DevicePatch Body { get; init; }
}
