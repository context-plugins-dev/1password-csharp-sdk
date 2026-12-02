using Password1.Models;

namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the PostApiScimV2Users operation.
/// </summary>
public sealed record PostApiScimV2UsersRequest
{
    public required ScimUser Body { get; init; }
}
