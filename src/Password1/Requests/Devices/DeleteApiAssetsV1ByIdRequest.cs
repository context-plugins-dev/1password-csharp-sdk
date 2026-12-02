namespace Password1.Requests.Devices;

/// <summary>
/// The inputs of the DeleteApiAssetsV1ById operation.
/// </summary>
public sealed record DeleteApiAssetsV1ByIdRequest
{
    /// <summary>
    /// The device's SaaS Manager ID.
    /// </summary>
    public required string Id { get; init; }
}
