namespace Password1.Requests.Devices;

/// <summary>
/// The inputs of the GetApiAssetsV1ById operation.
/// </summary>
public sealed record GetApiAssetsV1ByIdRequest
{
    /// <summary>
    /// The device's SaaS Manager ID.
    /// </summary>
    public required string Id { get; init; }
}
