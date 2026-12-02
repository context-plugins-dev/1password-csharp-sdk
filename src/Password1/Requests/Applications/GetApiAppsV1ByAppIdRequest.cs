namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the GetApiAppsV1ByAppId operation.
/// </summary>
public sealed record GetApiAppsV1ByAppIdRequest
{
    /// <summary>
    /// The application's SaaS Manager ID.
    /// </summary>
    public required string AppId { get; init; }
}
