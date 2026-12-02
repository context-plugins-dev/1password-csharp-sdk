using System;

namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the GetApiScimV2UsersByUserId operation.
/// </summary>
public sealed record GetApiScimV2UsersByUserIdRequest
{
    /// <summary>
    /// The user's SCIM resource ID.
    /// </summary>
    public required Guid UserId { get; init; }
}
