using Password1.Models;

namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the PatchApiAppsV1ById operation.
/// </summary>
public sealed record PatchApiAppsV1ByIdRequest
{
    /// <summary>
    /// The application's SaaS Manager ID.
    /// </summary>
    public required string Id { get; init; }

    public required AppPatch Body { get; init; }
}
