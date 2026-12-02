using Password1.Models;

namespace Password1.Requests.SignInAttempts;

/// <summary>
/// The inputs of the ListSignInAttemptsV2 operation.
/// </summary>
public sealed record ListSignInAttemptsV2Request
{
    public required EventRequest Body { get; init; }
}
