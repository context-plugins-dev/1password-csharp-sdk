using System;
using Password1.Models;

namespace Password1.Requests.Scim;

/// <summary>
/// The inputs of the PutApiScimV2UsersByUserId operation.
/// </summary>
public sealed record PutApiScimV2UsersByUserIdRequest
{
    /// <summary>
    /// The user's SCIM resource ID.
    /// </summary>
    public required Guid UserId { get; init; }

    public required ScimUser Body { get; init; }
}
