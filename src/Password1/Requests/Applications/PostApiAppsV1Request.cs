using Password1.Models;

namespace Password1.Requests.Applications;

/// <summary>
/// The inputs of the PostApiAppsV1 operation.
/// </summary>
public sealed record PostApiAppsV1Request
{
    public required AppPost Body { get; init; }
}
